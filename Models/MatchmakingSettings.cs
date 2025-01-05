using JetBrains.Annotations;

namespace SynapseZipping.Models;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record MatchmakingSettings
{
    public List<RequiredMod> RequiredMods { get; init; } = [];

    [UsedImplicitly(ImplicitUseTargetFlags.Members)]
    public record RequiredMod
    {
        public string GameVersion { get; init; } = string.Empty;

        public List<Mod> Mods { get; init; } = [];

        [UsedImplicitly(ImplicitUseTargetFlags.Members)]
        public record Mod
        {
            public string Id { get; init; } = string.Empty;

            public string Version { get; init; } = string.Empty;

            public string Url { get; init; } = string.Empty;

            public string Hash { get; init; } = string.Empty;
        }
    }
}
