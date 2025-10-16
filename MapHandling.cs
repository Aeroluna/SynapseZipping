using System.IO.Compression;
using System.Text.Json;
using SynapseZipping.Models;

namespace SynapseZipping;

public static class MapHandling
{
    public static void Run()
    {
        Configuration config = Configuration.Instance;
        string baseUrl = config.BaseUrl;

        DirectoryInfo directory = new(AppDomain.CurrentDomain.BaseDirectory);
        DirectoryInfo input = directory.CreateSubdirectory("input");
        DirectoryInfo zippedMaps = input.CreateSubdirectory("maps");
        DirectoryInfo output = directory.CreateSubdirectory("output");
        DirectoryInfo maps = output.CreateSubdirectory("maps");
        if (maps.Exists)
        {
            maps.Delete(true);
        }

        maps.Create();

        DirectoryInfo mapsFull = null!;
        if (config.ZipFullMaps)
        {
            mapsFull = output.CreateSubdirectory("mapsFull");

            if (mapsFull.Exists)
            {
                mapsFull.Delete(true);
            }

            mapsFull.Create();
        }

        DirectoryInfo tmp = directory.CreateSubdirectory("tmp");
        DirectoryInfo maptmp = tmp.CreateSubdirectory("maps");
        if (maptmp.Exists)
        {
            maptmp.Delete(true);
        }

        maptmp.Create();

        List<string> failures = [];

        Console.WriteLine("Creating settings for maps...");
        foreach (FileInfo zipFile in zippedMaps.EnumerateFiles())
        {
            DirectoryInfo zipTmp = new(Path.Combine(maptmp.FullName, Path.GetFileNameWithoutExtension(zipFile.Name)));
            Console.WriteLine($"Extracting [{zipFile}] to [{zipTmp}]");
            ZipFile.ExtractToDirectory(zipFile.FullName, zipTmp.FullName);
        }

        ServerSettings serverSettings = new();

        foreach (DirectoryInfo extractedDir in maptmp.EnumerateDirectories())
        {
            FileInfo infoFile = new(Path.Combine(extractedDir.FullName, "info.dat"));
            Console.WriteLine($"Reading [{infoFile}]");
            string infoJson = File.ReadAllText(infoFile.FullName);
            Info info = JsonSerializer.Deserialize<Info>(infoJson) ?? throw new InvalidOperationException();
            Console.WriteLine($"Deserialized info for [{info.SongName}]");

            if (info.DifficultyBeatmapSets.Count > 1)
            {
                Console.WriteLine($"WARNING: [{info.SongName}] has multiple characteristics?");
            }

            DifficultyBeatmapSet? difficultyBeatmapSet =
                info.DifficultyBeatmapSets.FirstOrDefault(n => n.BeatmapCharacteristicName == "Lawless");
            difficultyBeatmapSet ??=
                info.DifficultyBeatmapSets.FirstOrDefault(n => n.BeatmapCharacteristicName == "Standard");
            if (difficultyBeatmapSet == null)
            {
                failures.Add(info.SongName);
                Console.WriteLine(
                    $"Failed to find valid characteristic. Found: {string.Join(", ", info.DifficultyBeatmapSets.Select(n => n.BeatmapCharacteristicName))}");
                continue;
            }

            DifficultyBeatmap? difficultyBeatmap = difficultyBeatmapSet.DifficultyBeatmaps.MaxBy(n => n.DifficultyRank);
            if (difficultyBeatmap == null)
            {
                failures.Add(info.SongName);
                Console.WriteLine(
                    $"Failed to find valid difficultyBeatmap. Found: {string.Join(", ", difficultyBeatmapSet.DifficultyBeatmaps)}");
                continue;
            }

            FileInfo bundle2019 = new(Path.Combine(extractedDir.FullName, "bundleWindows2019.vivify"));
            if (!bundle2019.Exists)
            {
                failures.Add(info.SongName);
                Console.WriteLine("Failed to find bundleWindows2019.vivify");
                continue;
            }

            FileInfo bundle2021 = new(Path.Combine(extractedDir.FullName, "bundleWindows2021.vivify"));
            if (!bundle2021.Exists)
            {
                failures.Add(info.SongName);
                Console.WriteLine("Failed to find bundleWindows2021.vivify");
                continue;
            }

            FileInfo bundleAnd2021 = new(Path.Combine(extractedDir.FullName, "bundleAndroid2021.vivify"));
            if (bundleAnd2021.Exists)
            {
                //Console.WriteLine($"testing android: {bundleAnd2021.ValidateCrc(info.CustomData.AssetBundle.Android2021).Result}");
            }

            Task<bool> validate2019 = bundle2019.ValidateCrc(info.CustomData.AssetBundle.Windows2019);
            Task<bool> validate2021 = bundle2021.ValidateCrc(info.CustomData.AssetBundle.Windows2021);
            Task<bool[]> all = Task.WhenAll(validate2019, validate2021);
            if (all.Result.Any(n => !n))
            {
                failures.Add(info.SongName);
                continue;
            }

            List<FileInfo> validFiles =
            [
                infoFile,
                new(Path.Combine(extractedDir.FullName, info.CoverImageFileName)),
                new(Path.Combine(extractedDir.FullName, info.SongFileName))
            ];
            validFiles.AddRange(info.CustomData.Contributors.Select(
                n => new FileInfo(Path.Combine(extractedDir.FullName, n.IconPath))));
            validFiles.AddRange(
                info
                    .DifficultyBeatmapSets.SelectMany(n => n.DifficultyBeatmaps)
                    .Select(n => new FileInfo(Path.Combine(extractedDir.FullName, n.BeatmapFileName))));

            string validFileName = info.SongName.ReplaceInvalidChars();
            FileInfo zip2019 = Utils.ZipFiles(
                Path.Combine(maps.FullName, $"{validFileName}_2019"),
                validFiles.Concat([bundle2019]));
            FileInfo zip2021 = Utils.ZipFiles(
                Path.Combine(maps.FullName, $"{validFileName}_2021"),
                validFiles.Concat([bundle2021]));

            string hash2019 = zip2019.Md5Hash();
            string hash2021 = zip2021.Md5Hash();

            string zip2019Name = $"{Path.GetFileNameWithoutExtension(zip2019.Name)}_{hash2019[..7]}.zip";
            string zip2021Name = $"{Path.GetFileNameWithoutExtension(zip2021.Name)}_{hash2021[..7]}.zip";
            Console.WriteLine($"Renaming to [{zip2019Name}]");
            File.Move(zip2019.FullName, Path.Combine(zip2019.Directory!.FullName, zip2019Name));
            Console.WriteLine($"Renaming to [{zip2021Name}]");
            File.Move(zip2021.FullName, Path.Combine(zip2021.Directory!.FullName, zip2021Name));

            if (config.ZipFullMaps)
            {
                FileInfo zipFull = Utils.ZipFiles(
                    Path.Combine(mapsFull.FullName, $"{validFileName}"),
                    validFiles.Concat([bundle2019, bundle2021]));
                string hashFull = zipFull.Md5Hash();
                string zipFullName = $"{Path.GetFileNameWithoutExtension(zipFull.Name)}_{hashFull[..7]}.zip";
                Console.WriteLine($"Renaming to [{zipFullName}]");
                File.Move(zipFull.FullName, Path.Combine(zipFull.Directory!.FullName, zipFullName));
            }

            ServerSettings.Map.Download download2019 = new()
            {
                GameVersion = config.GameVersion2019,
                Url = string.Join("/", baseUrl, maps.Name, zip2019Name),
                Hash = hash2019
            };

            ServerSettings.Map.Download download2021 = new()
            {
                GameVersion = config.GameVersion2021,
                Url = string.Join("/", baseUrl, maps.Name, zip2021Name),
                Hash = hash2021
            };

            ServerSettings.Map map = new()
            {
                Name = info.SongName,
                Characteristic = difficultyBeatmapSet.BeatmapCharacteristicName,
                Difficulty = (ushort)((difficultyBeatmap.DifficultyRank - 1) / 2)
            };

            map.Downloads.Add(download2019);
            map.Downloads.Add(download2021);
            serverSettings.Maps.Add(map);
        }

        if (failures.Count > 0)
        {
            Console.WriteLine($"Failed to handle: [{string.Join(", ", failures)}]");
        }

        string settingsPath = Path.Combine(output.FullName, "mapSettings.json");
        Console.WriteLine($"Creating maps settings [{settingsPath}]");
        File.WriteAllText(settingsPath, JsonSerializer.Serialize(serverSettings, Utils.PrettyOptions));
    }
}
