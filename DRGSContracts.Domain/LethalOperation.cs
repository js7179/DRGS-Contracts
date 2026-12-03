using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

public class LethalOperation : MissionBase
{
    [JsonPropertyName("class"), JsonRequired]
    public PlayerClass ClassLock { get; init; }
}