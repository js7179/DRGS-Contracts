using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<Biome>))]
public enum Biome
{
    [JsonStringEnumMemberName("crystallineCaverns"), Display(Name = "Crystalline Caverns")]
    CrystallineCaverns,
    
    [JsonStringEnumMemberName("magmaCore"), Display(Name = "Magma Core")]
    MagmaCore,
    
    [JsonStringEnumMemberName("hollowBough"), Display(Name = "Hollow Bough")]
    HollowBough,
    
    [JsonStringEnumMemberName("saltPits"), Display(Name = "Salt Pits")]
    SaltPits,
    
    [JsonStringEnumMemberName("azureWeald"), Display(Name = "Azure Weald")]
    AzureWeald,
    
    // The below members are DLC biomes, included just in case they are added to the rotation.
    [JsonStringEnumMemberName("glacialStrata"), Display(Name = "Glacial Strata")]
    GlacialStrata, 
    
    [JsonStringEnumMemberName("sandblastedCorridor"), Display(Name = "Sandblasted Corridor")]
    SandblastedCorridor,
}

[ExcludeFromCodeCoverage]
public static class BiomeExtensions
{
    extension(Biome biome)
    {
        /// <summary>
        /// Human-readable name of the biome, for display on frontends
        /// </summary>
        public string DisplayName =>
            typeof(Biome).GetMember(biome.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName() ?? biome.ToString();
    }
}