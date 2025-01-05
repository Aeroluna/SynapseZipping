using System.Text.Json.Serialization;
using JetBrains.Annotations;

namespace SynapseZipping.Models;

[UsedImplicitly(ImplicitUseTargetFlags.Members)]
public record GithubRepo
{
    [JsonPropertyName("private")]
    public bool Private { get; init; }
}
