using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<WeaponTags>))]
public enum WeaponTags
{
    // Damage type
    [JsonStringEnumMemberName("kinetic"), Display(Name = "Kinetic")]
    Kinetic,
    [JsonStringEnumMemberName("fire"), Display(Name = "Fire")]
    Fire,
    [JsonStringEnumMemberName("electric"), Display(Name = "Electric")]
    Electric,
    [JsonStringEnumMemberName("cold"), Display(Name = "Cold")]
    Cold,
    [JsonStringEnumMemberName("acid"), Display(Name = "Acid")]
    Acid,
    [JsonStringEnumMemberName("plasma"), Display(Name = "Plasma")]
    Plasma,

    // Family
    [JsonStringEnumMemberName("light"), Display(Name = "Light")]
    Light,
    [JsonStringEnumMemberName("medium"), Display(Name = "Medium")]
    Medium,
    [JsonStringEnumMemberName("heavy"), Display(Name = "Heavy")]
    Heavy,
    [JsonStringEnumMemberName("throwable"), Display(Name = "Throwable")]
    Throwable,
    [JsonStringEnumMemberName("construct"), Display(Name = "Construct")]
    Construct,

    // Weapon type
    [JsonStringEnumMemberName("projectile"), Display(Name = "Projectile")]
    Projectile,
    [JsonStringEnumMemberName("explosive"), Display(Name = "Explosive")] 
    Explosive,
    [JsonStringEnumMemberName("drone"), Display(Name = "Drone")]
    Drone,
    [JsonStringEnumMemberName("turret"), Display(Name = "Turret")]
    Turret,
    [JsonStringEnumMemberName("groundzone"), Display(Name = "Groundzone")]
    Groundzone,

    // Firing type
    [JsonStringEnumMemberName("precise"), Display(Name = "Precise")]
    Precise,
    [JsonStringEnumMemberName("spray"), Display(Name = "Spray")]
    Spray,
    [JsonStringEnumMemberName("area"), Display(Name = "Area")]
    Area,
    [JsonStringEnumMemberName("beam"), Display(Name = "Beam")]
    Beam,
    [JsonStringEnumMemberName("lasting"), Display(Name = "Lasting")]
    Lasting,
}

[ExcludeFromCodeCoverage]
public static class WeaponTagsExtension
{
    extension(WeaponTags weaponTags)
    {
        /// <summary>
        /// Human-readable name of the weapon tag, for display on frontends
        /// </summary>
        public string DisplayName =>
            typeof(Biome).GetMember(weaponTags.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName() ?? weaponTags.ToString();
    }
}