using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[ExcludeFromCodeCoverage]
public class ArtifactConstraints
{
    [JsonPropertyName("starting"), JsonRequired]
    public Artifact[] StartingArtifacts { get; init; } = [];
    
    [JsonPropertyName("banned"), JsonRequired]
    public Artifact[] BannedArtifacts { get; init; } = [];
}