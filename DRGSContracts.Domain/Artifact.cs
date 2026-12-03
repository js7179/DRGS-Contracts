using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<Artifact>))]
public enum Artifact
{
    [JsonStringEnumMemberName("leafClover"), Display(Name = "5 Leaf Clover")]
    LeafClover,
    [JsonStringEnumMemberName("ammoRig"), Display(Name = "Ammo Rig")]
    AmmoRig,
    [JsonStringEnumMemberName("ancientKnowledge"), Display(Name = "Ancient Knowledge")]
    AncientKnowledge,
    [JsonStringEnumMemberName("armorGrease"), Display(Name = "Armor Grease")]
    ArmorGrease,
    [JsonStringEnumMemberName("barleyBulbJuice"), Display(Name = "Barley Bulb Juice")]
    BarleyBulbJuice,
    [JsonStringEnumMemberName("bltRationPack"), Display(Name = "BLT Ration Pack")]
    BLTRationPack,
    [JsonStringEnumMemberName("brnShieldBelt"), Display(Name = "BRN Shield Belt")]
    BRNShieldBelt,
    [JsonStringEnumMemberName("chemistKit"), Display(Name = "Chemist Kit")]
    ChemistKit,
    [JsonStringEnumMemberName("clipboardGrudges"), Display(Name = "Clipboard of Grudges")]
    ClipboardGrudges,
    [JsonStringEnumMemberName("companyIssuedMagnet"), Display(Name = "Company-issued Magnet")]
    CompanyIssuedMagnet,
    [JsonStringEnumMemberName("dTag"), Display(Name = "D-Tag")]
    DTag,
    [JsonStringEnumMemberName("diverManual"), Display(Name = "Diver's Manual")]
    DiverManual,
    [JsonStringEnumMemberName("drgCoupon"), Display(Name = "DRG Coupon")]
    DRGCoupon,
    [JsonStringEnumMemberName("energyBars"), Display(Name = "Energy Bars")]
    EnergyBars,
    [JsonStringEnumMemberName("frzShieldBelt"), Display(Name = "FRZ Shield Belt")]
    FRZShieldBelt,
    [JsonStringEnumMemberName("goldScanner"), Display(Name = "Gold Scanner")]
    GoldScanner,
    [JsonStringEnumMemberName("goldTippedBullets"), Display(Name = "Gold-Tipped Bullets")]
    GoldTippedBullets,
    [JsonStringEnumMemberName("huuliBait"), Display(Name = "Huuli Bait")]
    HuuliBait,
    [JsonStringEnumMemberName("jetBoots"), Display(Name = "Jet Boots")]
    JetBoots,
    [JsonStringEnumMemberName("mortini"), Display(Name = "Mortini")]
    Mortini,
    [JsonStringEnumMemberName("multiTool"), Display(Name = "Multi Tool")]
    MultiTool,
    [JsonStringEnumMemberName("nitraScanner"), Display(Name = "Nitra Scanner")]
    NitraScanner,
    [JsonStringEnumMemberName("nitragenicPowder"), Display(Name = "Nitragenic Powder")]
    NitragenicPowder,
    [JsonStringEnumMemberName("payWinConsole"), Display(Name = "Pay2Win Console")]
    PayWinConsole,
    [JsonStringEnumMemberName("pickAxtender"), Display(Name = "Pick Axtender")]
    PickAxtender,
    [JsonStringEnumMemberName("pickledNitra"), Display(Name = "Pickled Nitra")]
    PickledNitra,
    [JsonStringEnumMemberName("piercingProjectiles"), Display(Name = "Piercing Projectiles")]
    PiercingProjectiles,
    [JsonStringEnumMemberName("popupTripod"), Display(Name = "Popup Tripod")]
    PopupTripod,
    [JsonStringEnumMemberName("redSugarCube"), Display(Name = "Red Sugar Cube")]
    RedSugarCube,
    [JsonStringEnumMemberName("reflexCalibrator"), Display(Name = "Reflex Calibrator")]
    ReflexCalibrator,
    [JsonStringEnumMemberName("rogueishCravat"), Display(Name = "Rogueish Cravat")]
    RogueishCravat,
    [JsonStringEnumMemberName("saltyPretzel"), Display(Name = "Salty Pretzel")]
    SaltyPretzel,
    [JsonStringEnumMemberName("squintee"), Display(Name = "Squint-EE5")]
    SquintEE,
    [JsonStringEnumMemberName("tacticalCookie"), Display(Name = "Tactical Cookie")]
    TacticalCookie,
    [JsonStringEnumMemberName("mocap"), Display(Name = "The MoCap")]
    MoCap,
    [JsonStringEnumMemberName("turboEncabulator"), Display(Name = "Turbo Encabulator")]
    TurboEncabulator,
    [JsonStringEnumMemberName("ultraclock"), Display(Name = "Ultraclock")]
    Ultraclock,
    [JsonStringEnumMemberName("vitaminerPills"), Display(Name = "Vita-miner Pills")]
    VitaminerPills,
    [JsonStringEnumMemberName("weaponBox"), Display(Name = "Weapon Box")]
    WeaponBox,
    [JsonStringEnumMemberName("xpScanner"), Display(Name = "XP Scanner")]
    XPScanner
}

[ExcludeFromCodeCoverage]
public static class ArtifactExtension
{
    extension(Artifact artifact)
    {
        /// <summary>
        /// Human-readable name of the artifact, for display on frontends
        /// </summary>
        public string DisplayName =>
            typeof(Artifact).GetMember(artifact.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName() ?? artifact.ToString();
    }
}