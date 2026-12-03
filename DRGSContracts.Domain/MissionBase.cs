using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace DRGSContracts.Domain;

[ExcludeFromCodeCoverage]
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(VanguardContract), "vc")]
[JsonDerivedType(typeof(LethalOperation), "lo")]
public abstract class MissionBase
{
    [JsonPropertyName("id"), JsonRequired] 
    public string Id { get;
        init => 
            field = (IdPattern.IsMatch(value)) ? value 
                : throw new ArgumentException($"Invalid mission id '{value}'", nameof(Id));
    }
    
    [JsonPropertyName("biome"), JsonRequired]
    public Biome Biome { get; init; }

    [JsonPropertyName("startTime"), JsonRequired]
    public DateTimeOffset StartTime { get; init; }
    
    [JsonPropertyName("endTime"), JsonRequired]
    public DateTimeOffset EndTime { get; init; }

    [JsonPropertyName("scrapedAt"), JsonRequired]
    public DateTimeOffset ScrapedAt { get; init; }

    [JsonPropertyName("weapons"), JsonRequired]
    public WeaponConstraints WeaponConstraints { get; init; } = new();
    
    [JsonPropertyName("artifacts"), JsonRequired]
    public ArtifactConstraints ArtifactConstraints { get; init; } = new();
        
    [JsonPropertyName("isMutatorMadness"), JsonRequired]
    public bool IsMutatorMadness { get; init; }

    [JsonPropertyName("mutators"), JsonRequired]
    public Mutator[] Mutators { get; init; } = [];
    
    /// <summary>
    /// Regular expression pattern checking that contract ID matches the given format
    /// </summary>
    private static readonly Regex IdPattern = new(@"^[A-Z]{2}-[0-9]{3}-[0-9]{3}$", RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture);
}