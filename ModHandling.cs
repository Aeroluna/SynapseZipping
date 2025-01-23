using System.Security.Cryptography;
using System.Text.Json;
using SynapseZipping.Models;

namespace SynapseZipping;

public static class ModHandling
{
    public const string BEATMODS_URL = "https://beatmods.com";
    public const string BEATMODS_API_URL = $"{BEATMODS_URL}/api/v1/mod";

    private static readonly Dictionary<string, string[]> _requiredMods = new()
    {
        { "1.29.1", ["BeatSaberMarkupLanguage", "Ini Parser", "BS Utils", "CustomJSONData", "SongCore", "SiraUtil", "Heck", "LookupID", "Chroma", "NoodleExtensions", "Vivify", "AudioLink", "Synapse", "CameraUtils"] },
        { "1.34.2", ["BeatSaberMarkupLanguage", "Ini Parser", "BS Utils", "CustomJSONData", "SongCore", "SiraUtil", "Heck", "LookupID", "Chroma", "NoodleExtensions", "Vivify", "AudioLink", "Synapse", "CameraUtils", "AssetBundleLoadingTools", "System.IO.Compression", "System.IO.Compression.FileSystem"] },
        { "1.37.1", ["BeatSaberMarkupLanguage", "CustomJSONData", "SongCore", "SiraUtil", "Heck", "LookupID", "Chroma", "NoodleExtensions", "Vivify", "AudioLink", "Synapse", "CameraUtils", "AssetBundleLoadingTools", "System.IO.Compression", "System.IO.Compression.FileSystem"] },
        { "1.39.1", ["BeatSaberMarkupLanguage", "CustomJSONData", "SongCore", "SiraUtil", "Heck", "LookupID", "Chroma", "NoodleExtensions", "Vivify", "AudioLink", "Synapse", "CameraUtils", "AssetBundleLoadingTools", "System.IO.Compression", "System.IO.Compression.FileSystem"] },
        { "1.40.0", ["BeatSaberMarkupLanguage", "CustomJSONData", "SongCore", "SiraUtil", "Heck", "LookupID", "Chroma", "NoodleExtensions", "Vivify", "AudioLink", "Synapse", "CameraUtils", "AssetBundleLoadingTools", "System.IO.Compression", "System.IO.Compression.FileSystem"] }
    };

    private static readonly List<string> _repos =
    [
        "Aeroluna/CustomJSONData",
        "Aeroluna/Heck",
        "Aeroluna/Vivify",
        "Aeroluna/Synapse"
    ];

    public static async Task Run(string baseUrl)
    {
        DirectoryInfo directory = new(AppDomain.CurrentDomain.BaseDirectory);
        DirectoryInfo zippedMods = directory.CreateSubdirectory("zippedMods");
        DirectoryInfo output = directory.CreateSubdirectory("output");

        DirectoryInfo tmp = directory.CreateSubdirectory("modtmp");
        if (tmp.Exists)
        {
            ////tmp.Delete(true);
        }

        tmp.Create();

        DirectoryInfo githubtmp = directory.CreateSubdirectory("githubtmp");
        githubtmp.Create();

        DirectoryInfo repoassets = directory.CreateSubdirectory("repoassets");
        repoassets.Create();

        List<Version> gameVersions = _requiredMods.Keys.Select(n => new Version(n)).OrderBy(n => n).ToList();

        Dictionary<string, Dictionary<string, ModInfo>> allFoundMods = new();
        foreach (string gameVersion in _requiredMods.Keys)
        {
            allFoundMods[gameVersion] = new Dictionary<string, ModInfo>();
        }

        foreach (FileInfo zipFile in zippedMods.EnumerateFiles())
        {
            string[] splits = zipFile.Name.Split('-');
            string[] versionSplits = splits[1].Split('+');
            string gameVersion = versionSplits[1];
            string name = splits[0];
            allFoundMods[GetMinimumGameVersion(gameVersion)][name] =
                new ModInfo
                {
                    Name = splits[0],
                    Url = zipFile.FullName,
                    Version = new Version(versionSplits[0]),
                    DoWarn = true
                };
        }

        List<FileInfo> fileInfos = [];

        MatchmakingSettings matchmakingSettings = new();

        HashSet<ExternalRelease> externalReleases = [];

        using HttpClient beatmodsHttpClient = new();
        using HttpClient githubHttpClient = new();
        githubHttpClient.DefaultRequestHeaders.Add("Authorization", "Bearer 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");
        githubHttpClient.DefaultRequestHeaders.Add("User-Agent", "request");

        if (_repos.Count > 0)
        {
            await Task.WhenAll(_repos.Select(
                async repo =>
                {
                    // ReSharper disable once AccessToDisposedClosure
                    HttpClient httpClient = githubHttpClient;
                    using HttpRequestMessage repoRequest = new(
                        HttpMethod.Get,
                        $"https://api.github.com/repos/{repo}");
                    repoRequest.Headers.Add("Accept", "application/vnd.github+json");
                    string infoJson = await (await httpClient.SendAsync(repoRequest)).Content.ReadAsStringAsync();
                    GithubRepo? repoInfo = JsonSerializer.Deserialize<GithubRepo>(infoJson);
                    if (repoInfo == null)
                    {
                        Console.WriteLine($"Failed to find repo [{repo}]");
                        return;
                    }

                    using HttpRequestMessage releasesRequest = new(
                        HttpMethod.Get,
                        $"https://api.github.com/repos/{repo}/releases");
                    releasesRequest.Headers.Add("Accept", "application/vnd.github+json");
                    string json = await (await httpClient.SendAsync(releasesRequest)).Content.ReadAsStringAsync();
                    List<GithubRelease>? releases = JsonSerializer.Deserialize<List<GithubRelease>>(json);
                    if (releases == null)
                    {
                        Console.WriteLine($"Failed to find releases for [{repo}]");
                        return;
                    }

                    bool privateRepo = repoInfo.Private;
                    foreach (GithubRelease.GithubAsset releaseAsset in releases.Where(n => !n.Draft).SelectMany(n => n.Assets))
                    {
                        try
                        {
                            ExternalRelease externalRelease = releaseAsset.ToExternalRelease();

                            if (!_requiredMods.TryGetValue(
                                    externalRelease.GameVersion,
                                    out string[]? versionMods) ||
                                !versionMods.Contains(externalRelease.Name))
                            {
                                continue;
                            }

                            if (privateRepo)
                            {
                                string minGameVersion = GetMinimumGameVersion(externalRelease.GameVersion);

                                if (allFoundMods.TryGetValue(minGameVersion, out Dictionary<string, ModInfo>? modInfos) &&
                                    modInfos.TryGetValue(externalRelease.Name, out ModInfo? modInfo) &&
                                    modInfo.Version >= externalRelease.Version)
                                {
                                    continue;
                                }

                                string url = externalRelease.GithubReleaseUrl;
                                FileInfo downloaded = new(
                                    Path.Combine(
                                        repoassets.FullName,
                                        releaseAsset.Name));
                                if (!downloaded.Exists)
                                {
                                    Console.WriteLine($"Downloading [{downloaded.Name}] from [{url}]");
                                    await DownloadGithubRelease(externalRelease.GithubReleaseUrl, downloaded.FullName);
                                }

                                allFoundMods[minGameVersion][externalRelease.Name] =
                                    new ModInfo
                                    {
                                        Name = externalRelease.Name,
                                        Url = downloaded.FullName,
                                        Version = externalRelease.Version,
                                        DoWarn = true
                                    };
                            }
                            else
                            {
                                externalRelease = new ExternalRelease
                                {
                                    Name = externalRelease.Name,
                                    Url = externalRelease.Url,
                                    Version = externalRelease.Version,
                                    GameVersion = GetMinimumGameVersion(externalRelease.GameVersion),
                                    GithubReleaseUrl = externalRelease.GithubReleaseUrl
                                };
                                externalReleases.Add(externalRelease);
                            }
                        }
                        catch (Exception)
                        {
                            // ignored
                        }
                    }
                }));
        }

        foreach ((string gameVersion, string[] mods) in _requiredMods)
        {
            // damn aliasing
            string versionLookup = gameVersion switch
            {
                "1.29.1" => "1.29.0",
                //"1.37.5" => "1.37.4",
                _ => gameVersion
            };

            string beatModsUrl = $"{BEATMODS_API_URL}?gameVersion={versionLookup}";
            string json = beatmodsHttpClient.GetStringAsync(beatModsUrl).Result;
            List<BeatModsMod>? beatModsMods = JsonSerializer.Deserialize<List<BeatModsMod>>(json);
            if (beatModsMods == null)
            {
                Console.WriteLine($"Failed to find BeatMods mods at [{beatModsUrl}]");
                continue;
            }

            foreach (BeatModsMod beatModsMod in beatModsMods)
            {
                if (!mods.Contains(beatModsMod.Name))
                {
                    continue;
                }

                try
                {
                    externalReleases.Add(beatModsMod.ToExternalRelease(gameVersion));
                }
                catch (Exception)
                {
                    // ignored
                }
            }
        }

        foreach ((string gameVersion, string[] mods) in _requiredMods)
        {
            Dictionary<string, ModInfo> foundMods = allFoundMods[gameVersion];
            foreach (ExternalRelease externalRelease in externalReleases)
            {
                string name = externalRelease.Name;
                if (!mods.Contains(name) || gameVersion != externalRelease.GameVersion)
                {
                    continue;
                }

                if (foundMods.TryGetValue(name, out ModInfo? alreadyFound))
                {
                    if (alreadyFound.Version >= externalRelease.Version)
                    {
                        continue;
                    }

                    if (alreadyFound.DoWarn)
                    {
                        Console.WriteLine($"WARNING: Found newer version of mod [{name}] externally!");
                    }
                }

                Console.WriteLine($"Found [{name}@{externalRelease.Version}] for [{gameVersion}]");

                string url = externalRelease.Url;
                Version version = externalRelease.Version;

                ModInfo modInfo;
                if (!string.IsNullOrEmpty(externalRelease.GithubReleaseUrl))
                {
                    modInfo = new GithubModInfo
                    {
                        Name = name,
                        Url = url,
                        Version = version,
                        ReleaseUrl = externalRelease.GithubReleaseUrl
                    };
                }
                else
                {
                    modInfo = new ModInfo
                    {
                        Name = name,
                        Url = url,
                        Version = version
                    };
                }

                foundMods[name] = modInfo;
            }

            string[] missing = mods.Except(foundMods.Keys).ToArray();
            if (missing.Length > 0)
            {
                Console.WriteLine($"WARNING: Could not find mods [{string.Join(", ", missing)}] for [{gameVersion}]");
            }

            MatchmakingSettings.RequiredMod requiredMod = new()
            {
                GameVersion = gameVersion
            };

            foreach (ModInfo modInfo in foundMods.Values)
            {
                string url;
                string hash;
                if (modInfo.Url.StartsWith(BEATMODS_URL))
                {
                    url = modInfo.Url;
                    FileInfo downloaded = new(Path.Combine(tmp.FullName, $"{modInfo.Name}-{modInfo.Version}+{gameVersion}.zip"));
                    if (!downloaded.Exists)
                    {
                        Console.WriteLine($"Downloading [{downloaded.Name}] from [{modInfo.Url}]");
                        await using FileStream fileStream = new(downloaded.FullName, FileMode.CreateNew);
                        using HttpResponseMessage response = beatmodsHttpClient.GetAsync(modInfo.Url).Result;
                        using MemoryStream memStream = new();
                        response.Content.CopyToAsync(memStream).Wait();
                        byte[] bytes = memStream.ToArray();
                        fileStream.Write(bytes);
                        string hex = Convert.ToHexString(MD5.HashData(bytes));
                        hash = hex.Replace("-", string.Empty).ToLower();
                    }
                    else
                    {
                        hash = downloaded.Md5Hash();
                    }
                }
                else if (modInfo is GithubModInfo githubModInfo)
                {
                    url = githubModInfo.Url;
                    FileInfo downloaded = new(Path.Combine(githubtmp.FullName, $"{modInfo.Name}-{modInfo.Version}+{gameVersion}.zip"));
                    if (!downloaded.Exists)
                    {
                        Console.WriteLine($"Downloading [{downloaded.Name}] from [{githubModInfo.ReleaseUrl}]");
                        byte[] bytes = await DownloadGithubRelease(githubModInfo.ReleaseUrl, downloaded.FullName);
                        string hex = Convert.ToHexString(MD5.HashData(bytes));
                        hash = hex.Replace("-", string.Empty).ToLower();
                    }
                    else
                    {
                        hash = downloaded.Md5Hash();
                    }
                }
                else
                {
                    url = string.Join("/", baseUrl, "mods", Path.GetFileName(modInfo.Url));
                    FileInfo fileInfo = new(modInfo.Url);
                    hash = fileInfo.Md5Hash();
                    fileInfos.Add(fileInfo);
                }

                requiredMod.Mods.Add(
                    new MatchmakingSettings.RequiredMod.Mod
                    {
                        Id = modInfo.Name,
                        Version = $"^{modInfo.Version}",
                        Url = url,
                        Hash = hash
                    });
            }

            matchmakingSettings.RequiredMods.Add(requiredMod);
        }

        string settingsPath = Path.Combine(output.FullName, "modsSettings.json");
        Console.WriteLine($"Creating mods settings [{settingsPath}]");
        await File.WriteAllTextAsync(settingsPath, JsonSerializer.Serialize(matchmakingSettings, Utils.PrettyOptions));

        DirectoryInfo modsFolder = output.CreateSubdirectory("mods");
        if (modsFolder.Exists)
        {
            modsFolder.Delete(true);
        }

        modsFolder.Create();
        foreach (FileInfo fileInfo in fileInfos)
        {
            fileInfo.CopyTo(Path.Combine(modsFolder.FullName, fileInfo.Name));
        }

        return;

        string GetMinimumGameVersion(string gameVersion)
        {
            Version version = new(gameVersion);
            return gameVersions.First(n => n >= version).ToString();
        }

        async Task<byte[]> DownloadGithubRelease(string url, string filePath)
        {
            await using FileStream fileStream = new(filePath, FileMode.CreateNew);
            using HttpRequestMessage assetRequest = new(HttpMethod.Get, url);
            assetRequest.Headers.Add("Accept", "application/octet-stream");

            // ReSharper disable once AccessToDisposedClosure
            using HttpResponseMessage response = await githubHttpClient.SendAsync(assetRequest);
            response.EnsureSuccessStatusCode();
            using MemoryStream memStream = new();
            await response.Content.CopyToAsync(memStream);
            byte[] bytes = memStream.ToArray();
            fileStream.Write(bytes);
            return bytes;
        }
    }

    private record ModInfo
    {
        public string Name { get; init; } = string.Empty;

        public string Url { get; init; } = string.Empty;

        public Version Version { get; init; } = new();

        public bool DoWarn { get; init; }
    }

    private record GithubModInfo : ModInfo
    {
        public string ReleaseUrl { get; init; } = string.Empty;
    }
}
