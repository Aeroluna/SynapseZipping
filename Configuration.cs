using Microsoft.Extensions.Configuration;

namespace SynapseZipping;

public class Configuration
{
    public static Configuration Instance
    {
        get { return _instance ??= new Configuration(); }
    }

    private static Configuration? _instance;

    private Configuration()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();
        IConfigurationSection general = config.GetSection("General");
        GameVersion2019 = general["GameVersion2019"] ?? "";
        GameVersion2021 = general["GameVersion2021"] ?? "";
        BaseUrl = general["BaseUrl"] ?? "";

        IConfigurationSection maps = config.GetSection("Maps");
        if (bool.TryParse(maps["ZipFullMaps"], out bool zipFullMaps))
        {
            ZipFullMaps = zipFullMaps;
        }

        IConfigurationSection mods = config.GetSection("Mods");
        IConfigurationSection requiredModsSection = mods.GetSection("RequiredMods");
        RequiredMods = requiredModsSection
            .GetChildren()
            .ToDictionary(
                n => n.Key,
                n => n
                    .GetChildren()
                    .Select(m => m.Value ?? "")
                    .Where(m => !string.IsNullOrEmpty(m))
                    .ToArray());
        IConfigurationSection github = mods.GetSection("GitHub");
        Repos = github
            .GetSection("Repos")
            .GetChildren()
            .Select(n => n.Value ?? "")
            .Where(n => !string.IsNullOrEmpty(n))
            .ToArray();
        Token = github["Token"] ?? "";
        if (bool.TryParse(mods["ZipCombinedMods"], out bool zipCombinedMods))
        {
            ZipCombinedMods = zipCombinedMods;
        }
    }

    public string GameVersion2019 { get; }

    public string GameVersion2021 { get; }

    public string BaseUrl { get; }

    public bool ZipFullMaps { get; }

    public Dictionary<string, string[]> RequiredMods { get; }

    public string[] Repos { get; }

    public string Token { get; }

    public bool ZipCombinedMods { get; }
}
