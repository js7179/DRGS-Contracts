using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<PlayerClass>))]
public enum PlayerClass
{
    [JsonStringEnumMemberName("driller"), Display(Name = "Driller")]
    Driller,
    [JsonStringEnumMemberName("engineer"), Display(Name = "Engineer")]
    Engineer,
    [JsonStringEnumMemberName("gunner"), Display(Name = "Gunner")]
    Gunner,
    [JsonStringEnumMemberName("scout"), Display(Name = "Scout")]
    Scout,
    
    // The below members are DLC classes, included just in case they are added to the rotation.
    [JsonStringEnumMemberName("demolisher"), Display(Name = "Demolisher")]
    Demolisher,
    [JsonStringEnumMemberName("brawler"), Display(Name = "Brawler")]
    Brawler
}

[ExcludeFromCodeCoverage]
public static class PlayerClassExtensions
{
    extension(PlayerClass playerClass)
    {
        /// <summary>
        /// Human-readable name of the class, for display on frontends
        /// </summary>
        public string DisplayName =>
            typeof(PlayerSubclass).GetMember(playerClass.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName() ?? playerClass.ToString();
    }
}