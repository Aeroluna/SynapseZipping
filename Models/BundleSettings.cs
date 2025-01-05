using JetBrains.Annotations;

namespace SynapseZipping.Models;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record BundleSettings
{
    public List<Bundle> TakeoverBundles { get; init; } = [];

    public List<Bundle> Bundles { get; init; } = [];

    [UsedImplicitly(ImplicitUseTargetFlags.Members)]
    public record Bundle
    {
        public string GameVersion { get; init; } = string.Empty;

        public string Url { get; init; } = string.Empty;

        public uint Hash { get; init; }
    }
}
