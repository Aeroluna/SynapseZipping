using System.Text.Json.Serialization;
using JetBrains.Annotations;

namespace SynapseZipping.Models;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record Info
{
    [JsonPropertyName("_songName")]
    public string SongName { get; init; } = string.Empty;

    [JsonPropertyName("_coverImageFilename")]
    public string CoverImageFileName { get; init; } = string.Empty;

    [JsonPropertyName("_songFilename")]
    public string SongFileName { get; init; } = string.Empty;

    [JsonPropertyName("_customData")]
    public CustomData CustomData { get; init; } = new();

    [JsonPropertyName("_difficultyBeatmapSets")]
    public List<DifficultyBeatmapSet> DifficultyBeatmapSets { get; init; } = [];
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record CustomData
{
    [JsonPropertyName("_assetBundle")]
    public AssetBundle AssetBundle { get; init; } = new();

    [JsonPropertyName("_contributors")]
    public List<Contributor> Contributors { get; init; } = [];
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record AssetBundle
{
    [JsonPropertyName("_windows2019")]
    public uint Windows2019 { get; init; }

    [JsonPropertyName("_windows2021")]
    public uint Windows2021 { get; init; }

    [JsonPropertyName("_android2019")]
    public uint Android2019 { get; init; }

    [JsonPropertyName("_android2021")]
    public uint Android2021 { get; init; }
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record Contributor
{
    [JsonPropertyName("_iconPath")]
    public string IconPath { get; init; } = string.Empty;
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record DifficultyBeatmapSet
{
    [JsonPropertyName("_beatmapCharacteristicName")]
    public string BeatmapCharacteristicName { get; init; } = string.Empty;

    [JsonPropertyName("_difficultyBeatmaps")]
    public List<DifficultyBeatmap> DifficultyBeatmaps { get; init; } = [];
}

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record DifficultyBeatmap
{
    [JsonPropertyName("_difficultyRank")]
    public ushort DifficultyRank { get; init; }

    [JsonPropertyName("_beatmapFilename")]
    public string BeatmapFileName { get; init; } = string.Empty;
}
