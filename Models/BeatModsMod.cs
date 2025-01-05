using System.Text.Json.Serialization;
using JetBrains.Annotations;

namespace SynapseZipping.Models;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record BeatModsMod
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("version")]
    public string Version { get; init; } = string.Empty;

    [JsonPropertyName("downloads")]
    public List<Download> Downloads { get; init; } = [];

    [UsedImplicitly(ImplicitUseTargetFlags.Members)]
    public record Download
    {
        [JsonPropertyName("url")]
        public string Url { get; init; } = string.Empty;
    }
}
