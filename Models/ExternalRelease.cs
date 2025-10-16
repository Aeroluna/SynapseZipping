namespace SynapseZipping.Models;

public static class ExternalReleaseExtensions
{
    public static ExternalRelease ToExternalRelease(this GithubRelease.GithubAsset release)
    {
        string name = release.Name;

        int dashIndex = name.IndexOf('-');
        if (dashIndex == -1)
        {
            throw new InvalidOperationException($"No '-' found in {name}");
        }

        int plusIndex = name.IndexOf('+', dashIndex + 1);
        if (plusIndex == -1)
        {
            throw new InvalidOperationException($"No '+' found in {name}");
        }

        int nextDashIndex = name.IndexOf('-', dashIndex + 1);
        if (nextDashIndex == -1)
        {
            throw new InvalidOperationException($"No second '-' found in {name}");
        }

        return new ExternalRelease
        {
            Name = name[..dashIndex],
            GameVersion = name[(plusIndex + 1)..nextDashIndex],
            FileName = name,
            Version = new Version(name[(dashIndex + 1)..plusIndex]),
            Url = release.BrowserDownloadUrl,
            GithubReleaseUrl = release.Url
        };
    }

    public static ExternalRelease ToExternalRelease(this BeatModsMod release, string gameVersion)
    {
        string version = release.Version;
        int plusIndex = version.IndexOf('+');
        if (plusIndex != -1)
        {
            version = version[..plusIndex];
        }

        string url = release.Downloads[0].Url;
        return new ExternalRelease
        {
            Name = release.Name,
            FileName = url[(url.LastIndexOf('/') + 1)..],
            GameVersion = gameVersion,
            Version = new Version(version),
            Url = ModHandling.BEATMODS_URL + url,
        };
    }
}

public record ExternalRelease
{
    public string Name { get; init; } = string.Empty;

    public string FileName { get; init; } = string.Empty;

    public string GameVersion { get; init; } = string.Empty;

    public Version Version { get; init; } = new();

    public string Url { get; init; } = string.Empty;

    public string GithubReleaseUrl { get; init; } = string.Empty;
}
