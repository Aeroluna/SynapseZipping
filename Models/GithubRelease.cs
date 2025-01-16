using System.Text.Json.Serialization;
using JetBrains.Annotations;

namespace SynapseZipping.Models;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GithubRelease
{
    [JsonPropertyName("assets")]
    public List<GithubAsset> Assets { get; init; } = [];

    [JsonPropertyName("draft")]
    public bool Draft { get; init; }

    [UsedImplicitly(ImplicitUseTargetFlags.Members)]
    public record GithubAsset
    {
        [JsonPropertyName("name")]
        public string Name { get; init; } = string.Empty;

        [JsonPropertyName("url")]
        public string Url { get; init; } = string.Empty;

        [JsonPropertyName("browser_download_url")]
        public string BrowserDownloadUrl { get; init; } = string.Empty;
    }
}
