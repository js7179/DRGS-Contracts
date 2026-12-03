using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

public class VanguardContract : MissionBase
{
    [JsonPropertyName("classMod"), JsonRequired]
    public PlayerSubclass SubclassLock { get; init; }
    
}