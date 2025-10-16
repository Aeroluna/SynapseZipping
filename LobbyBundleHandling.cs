using System.Text.Json;
using SynapseZipping.Models;

namespace SynapseZipping;

public static class LobbyBundleHandling
{
    public static void Run(string baseUrl)
    {
        DirectoryInfo directory = new(AppDomain.CurrentDomain.BaseDirectory);
        DirectoryInfo zippedMods = directory.CreateSubdirectory("zippedBundles");
        DirectoryInfo output = directory.CreateSubdirectory("output");

        DirectoryInfo bundleFolder = output.CreateSubdirectory("bundle");
        if (bundleFolder.Exists)
        {
            bundleFolder.Delete(true);
        }

        bundleFolder.Create();

        BundleSettings bundleSettings = new();
        foreach (FileInfo zipFile in zippedMods.EnumerateFiles())
        {
            string gameVersion;
            switch (zipFile.Name)
            {
                case "bundle_windows2019":
                case "takeover_windows2019":
                    gameVersion = "1.29.1";
                    break;

                case "bundle_windows2021":
                case "takeover_windows2021":
                    gameVersion = "1.34.2,1.37.1,1.39.1,1.40.0";
                    break;

                default:
                    Console.WriteLine($"Unknown zip file: [{zipFile.FullName}]");
                    continue;
            }
            uint hash = zipFile.GetCrc().Result;

            string newFileName = $"{zipFile.Name}_{hash}.vivify";
            zipFile.CopyTo(Path.Combine(bundleFolder.FullName, newFileName));

            string url = string.Join("/", baseUrl, "bundle", newFileName);

            BundleSettings.Bundle bundle = new()
            {
                GameVersion = gameVersion,
                Hash = hash,
                Url = url
            };

            if (zipFile.Name.StartsWith("takeover"))
            {
                bundleSettings.TakeoverBundles.Add(bundle);
            }
            else
            {
                bundleSettings.Bundles.Add(bundle);
            }
        }

        string settingsPath = Path.Combine(output.FullName, "bundleSettings.json");
        Console.WriteLine($"Creating bundle settings [{settingsPath}]");
        File.WriteAllText(settingsPath, JsonSerializer.Serialize(bundleSettings, Utils.PrettyOptions));
    }
}
