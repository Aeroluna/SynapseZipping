using JetBrains.Annotations;

namespace SynapseZipping.Models;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record ServerSettings
{
    public List<Map> Maps { get; init; } = [];

    [UsedImplicitly(ImplicitUseTargetFlags.Members)]
    public record Map
    {
        public string Name { get; init; } = string.Empty;

        public string Characteristic { get; init; } = string.Empty;

        public ushort Difficulty { get; init; }

        public List<Download> Downloads { get; init; } = [];

        [UsedImplicitly(ImplicitUseTargetFlags.Members)]
        public record Download
        {
            public string GameVersion { get; init; } = string.Empty;

            public string Url { get; init; } = string.Empty;

            public string Hash { get; init; } = string.Empty;
        }
    }
}
