using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[ExcludeFromCodeCoverage]
public class WeaponConstraints
{
    [JsonPropertyName("weaponSlots"), JsonRequired]
    public int WeaponSlots { get; init; } = 4;
    
    [JsonPropertyName("startingWeapon"), JsonRequired]
    public Weapon StartingWeapon { get; init; } = Weapon.NoStartingWeapon;

    [JsonPropertyName("onlyTags"), JsonRequired]
    public WeaponTags[] OnlyTags { get; init; } = [];

    [JsonPropertyName("bannedTags"), JsonRequired]
    public WeaponTags[] BannedTags { get; init; }= [];

    [JsonPropertyName("areUnlocksEarly"), JsonRequired]
    public bool AreUnlocksEarly { get; init; } = false;
}