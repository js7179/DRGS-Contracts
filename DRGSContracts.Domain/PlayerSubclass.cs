using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<PlayerSubclass>))]
public enum PlayerSubclass
{
    [JsonStringEnumMemberName("foreman"), Display(Name = "Foreman")]
    DrillerForeman,
    [JsonStringEnumMemberName("interrogator"), Display(Name = "Interrogator")]
    DrillerInterrogator,
    [JsonStringEnumMemberName("strongArmed"), Display(Name = "Strong Armed")]
    DrillerStrongArmed,
    
    [JsonStringEnumMemberName("maintenanceWorker"), Display(Name = "Maintenance Worker")]
    EngineerMaintenance,
    [JsonStringEnumMemberName("tinkerer"), Display(Name = "Tinkerer")]
    EngineerTinkerer,
    [JsonStringEnumMemberName("demolitionist"), Display(Name = "Demolitionist")]
    EngineerDemolitionist,
    
    [JsonStringEnumMemberName("weaponsSpecialist"), Display(Name = "Weapons Specialist")]
    GunnerSpecialist,
    [JsonStringEnumMemberName("juggernaut"), Display(Name = "Juggernaut")]
    GunnerJuggernaut,
    [JsonStringEnumMemberName("heavyGunner"), Display(Name = "Heavy Gunner")]
    GunnerHeavy,
    
    [JsonStringEnumMemberName("classic"), Display(Name = "Classic")]
    ScoutClassic,
    [JsonStringEnumMemberName("recon"), Display(Name = "Recon")]
    ScoutRecon,
    [JsonStringEnumMemberName("sharpShooter"), Display(Name = "Sharp Shooter")]
    ScoutSharpshooter,
    
    // The below members are DLC classes, included just in case they are added to the rotation.
    [JsonStringEnumMemberName("contractor"), Display(Name = "Contractor")]
    DemolisherContractor,
    [JsonStringEnumMemberName("gridrunner"), Display(Name = "Gridrunner")]
    DemolisherGridrunner,
    [JsonStringEnumMemberName("operator"), Display(Name = "Operator")]
    DemolisherOperator,
    
    [JsonStringEnumMemberName("crusher"), Display(Name = "Rusher")]
    BrawlerCrusher,
    [JsonStringEnumMemberName("renegade"), Display(Name = "Renegade")]
    BrawlerRenegade,
    [JsonStringEnumMemberName("enforcer"), Display(Name = "Enforcer")]
    BrawlerEnforcer,
}

[ExcludeFromCodeCoverage]
public static class SubclassExtensions
{
    extension(PlayerSubclass playerSubclass)
    {
        /// <summary>
        /// Gets the class this subclass is a member of
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when trying to get the superclass of a non-existent subclass</exception>
        public PlayerClass SuperClass => playerSubclass switch
        {
            PlayerSubclass.DrillerForeman or PlayerSubclass.DrillerInterrogator or PlayerSubclass.DrillerStrongArmed => PlayerClass.Driller,
            PlayerSubclass.EngineerMaintenance or PlayerSubclass.EngineerTinkerer or PlayerSubclass.EngineerDemolitionist => PlayerClass.Engineer,
            PlayerSubclass.GunnerSpecialist or PlayerSubclass.GunnerJuggernaut or PlayerSubclass.GunnerHeavy => PlayerClass.Gunner,
            PlayerSubclass.ScoutClassic or PlayerSubclass.ScoutRecon or PlayerSubclass.ScoutSharpshooter => PlayerClass.Scout,
            PlayerSubclass.DemolisherContractor or PlayerSubclass.DemolisherGridrunner or PlayerSubclass.DemolisherOperator => PlayerClass.Demolisher,
            PlayerSubclass.BrawlerCrusher or  PlayerSubclass.BrawlerRenegade or PlayerSubclass.BrawlerEnforcer => PlayerClass.Brawler,
            _ => throw new ArgumentOutOfRangeException(nameof(playerSubclass), playerSubclass, null)
        };
        
        /// <summary>
        /// Human-readable name of the artifact, for display on frontends
        /// </summary>
        public string DisplayName =>
            typeof(PlayerSubclass).GetMember(playerSubclass.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName() ?? playerSubclass.ToString();
    }
}