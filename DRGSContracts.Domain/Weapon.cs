using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<Weapon>))]
public enum Weapon
{
    [JsonStringEnumMemberName("_none"), Display(Name = "")]
    NoStartingWeapon = 0,
    [JsonStringEnumMemberName("deepcoreGk"), Display(Name = "Deepcore GK2")]
    DeepcoreGk,
    [JsonStringEnumMemberName("juryRiggedBoomstick"), Display(Name = "Jury-Rigged Boomstick")]
    JuryRiggedBoomstick,
    [JsonStringEnumMemberName("cryoGrenade"), Display(Name = "Cryo Grenade")]
    CryoGrenade,
    [JsonStringEnumMemberName("zhukovNuk"), Display(Name = "Zhukov NUK17")]
    ZhukovNuk,
    [JsonStringEnumMemberName("m1kClassic"), Display(Name = "M1000 Classic")]
    M1KClassic,
    [JsonStringEnumMemberName("voltaicStunSweeper"), Display(Name = "Voltaic Stun Sweeper")]
    VoltaicStunSweeper,
    [JsonStringEnumMemberName("thorBugTaser"), Display(Name = "TH-0R Bug Taser")]
    ThorBugTaser,
    [JsonStringEnumMemberName("arctekCryoGuard"), Display(Name = "Arc-Tek Cryo Guard")]
    ArctekCryoGuard,
    [JsonStringEnumMemberName("drakPlasmaCarbine"), Display(Name = "Drak-25 Plasma Carbine")]
    DrakPlasmaCarbine,
    [JsonStringEnumMemberName("nishankaBoltshark"), Display(Name = "Nishanka Boltshark X-80")]
    NishankaBoltshark,
    [JsonStringEnumMemberName("bulldogRevolver"), Display(Name = "\"Bulldog\" Heavy Revolver")]
    BulldogRevolver,
    [JsonStringEnumMemberName("leadStormMinigun"), Display(Name = "\"Lead Storm\" Powered Minigun")]
    LeadStormMinigun,
    [JsonStringEnumMemberName("incendiaryGrenade"), Display(Name = "Incendiary Grenade")]
    IncendiaryGrenade,
    [JsonStringEnumMemberName("brt7BurstFire"), Display(Name = "BRT7 Burst Fire Gun")]
    Brt7BurstFire,
    [JsonStringEnumMemberName("tacticalLeadburster"), Display(Name = "Tactical Leadburster")]
    TacticalLeadburster,
    [JsonStringEnumMemberName("thunderheadAutocannon"), Display(Name = "\"Thunderhead\" Heavy Autocannon")]
    ThunderheadAutocannon,
    [JsonStringEnumMemberName("fireflyDrone"), Display(Name = "Firefly Hunter Drone")]
    FireflyDrone,
    [JsonStringEnumMemberName("hurricaneGRS"), Display(Name = "\"Hurricane\" Guided Rocket System")]
    HurricaneGrs,
    [JsonStringEnumMemberName("seismicRepulsor"), Display(Name = "Seismic Repulsor")]
    SeismicRepulsor,
    [JsonStringEnumMemberName("armskoreCoilGun"), Display(Name = "ArmsKore Coil Gun")]
    ArmskoreCoilGun,
    [JsonStringEnumMemberName("warthogAuto"), Display(Name = "\"Warthog\" Auto 210")]
    WarthogAuto,
    [JsonStringEnumMemberName("hivoltThunderbird"), Display(Name = "Hi-Volt Thunderbird")]
    HivoltThunderbird,
    [JsonStringEnumMemberName("stubbySMG"), Display(Name = "\"Stubby\" Voltaic SMG")]
    StubbySmg,
    [JsonStringEnumMemberName("lmgTurret"), Display(Name = "LMG Gun Platform")]
    LmgTurret,
    [JsonStringEnumMemberName("voltaicFence"), Display(Name = "Voltaic Shock Fence")]
    VoltaicFence,
    [JsonStringEnumMemberName("lok1SmartRifle"), Display(Name = "LOK-1 Smart Rifle")]
    Lok1SmartRifle,
    [JsonStringEnumMemberName("deepcorePGL"), Display(Name = "Deepcore PGL")]
    DeepcorePgl,
    [JsonStringEnumMemberName("breachCutter"), Display(Name = "Breach Cutter")]
    BreachCutter,
    [JsonStringEnumMemberName("shardDiffractor"), Display(Name = "Shard Diffractor")]
    ShardDiffractor,
    [JsonStringEnumMemberName("plasmaBurster"), Display(Name = "Plasma Burster")]
    PlasmaBurster,
    [JsonStringEnumMemberName("shredderGrenade"), Display(Name = "Shredder Swarm Grenade")]
    ShredderGrenade,
    [JsonStringEnumMemberName("crsprFlamethrower"), Display(Name = "CRSPR Flamethrower")]
    CrsprFlamethrower,
    [JsonStringEnumMemberName("subata"), Display(Name = "Subata 120")]
    Subata,
    [JsonStringEnumMemberName("heGrenade"), Display(Name = "High Explosive Grenade")]
    HeGrenade,
    [JsonStringEnumMemberName("krakatoaTurret"), Display(Name = "Krakatoa Sentinel")]
    KrakatoaTurret,
    [JsonStringEnumMemberName("corrosivePump"), Display(Name = "Corrosive Sludge Pump")]
    CorrosivePump,
    [JsonStringEnumMemberName("coletteCooker"), Display(Name = "Colette Wave Cooker")]
    ColetteCooker,
    [JsonStringEnumMemberName("impactAxe"), Display(Name = "Impact Axe")]
    ImpactAxe,
    [JsonStringEnumMemberName("neurotoxinGrenade"), Display(Name = "Neurotoxin Grenade")]
    NeurotoxinGrenade,
    [JsonStringEnumMemberName("cryoCannon"), Display(Name = "Cryo Cannon")]
    CryoCannon,
    [JsonStringEnumMemberName("k1pViperDrone"), Display(Name = "K1-P Viper Drone")]
    K1PViperDrone,
    [JsonStringEnumMemberName("experimentalPlasmaCharger"), Display(Name = "Experimental Plasma Charger")]
    ExperimentalPlasmaCharger,

    [JsonStringEnumMemberName("twincoilBurster"), Display(Name = "Twincoil Arc Burster")]
    TwincoilBurster,
    [JsonStringEnumMemberName("dragonstormIncin"), Display(Name = "Dragonstorm Incinerator")]
    DragonstormIncin,
    [JsonStringEnumMemberName("proxMines"), Display(Name = "Proximity Mines")]
    ProxMines,
    [JsonStringEnumMemberName("chimeraFragcannon"), Display(Name = "Chimera Fragcannon")]
    ChimeraFragcannon,
    [JsonStringEnumMemberName("voltaicFieldGenerator"), Display(Name = "Voltaic Field Generator")]
    VoltaicFieldGenerator,
    [JsonStringEnumMemberName("slitherDrones"), Display(Name = "Slither Drones")]
    SlitherDrones,
    [JsonStringEnumMemberName("e1m1Scattergun"), Display(Name = "E1M1 Caustic Scattergun")]
    E1M1Scattergun,
    [JsonStringEnumMemberName("toxicSludgeSpreader"), Display(Name = "ToxicSludgeSpreader")]
    ToxicSludgeSpreader,
    [JsonStringEnumMemberName("springloadedRipper"), Display(Name = "Springloaded Ripper")]
    SpringloadedRipper,
    [JsonStringEnumMemberName("kaisongScissorRay"), Display(Name = "Kaisong Scissor Ray")]
    KaisongScissorRay,
    [JsonStringEnumMemberName("carrierDrone"), Display(Name = "Carrier Drone")]
    CarrierDrone,
    [JsonStringEnumMemberName("diffractorSpike"), Display(Name = "Diffractor spike")]
    DiffractorSpike,
    [JsonStringEnumMemberName("thunderlash"), Display(Name = "Thunderlash")]
    Thunderlash,
    [JsonStringEnumMemberName("nishankaOffloader"), Display(Name = "Nishanka Offloader")]
    NishankaOffloader,
    [JsonStringEnumMemberName("shockwaveEmitter"), Display(Name = "Shockwave Emitter")]
    ShockwaveEmitter,
    [JsonStringEnumMemberName("wristPulsar"), Display(Name = "Wrist Pulsar")]
    WristPulsar,
    [JsonStringEnumMemberName("crsprCleaver"), Display(Name = "CRSPR Cleaver")]
    CrsprCleaver,
    [JsonStringEnumMemberName("fistBomb"), Display(Name = "Fist Bomb")]
    FistBomb,
}

[ExcludeFromCodeCoverage]
public static class WeaponExtensions
{
    extension(Weapon weapon)
    {
        /// <summary>
        /// Human-readable name of the weapon, for display on frontends
        /// </summary>
        public string DisplayName =>
            typeof(Weapon).GetMember(weapon.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<DisplayAttribute>()?
                .GetName() ?? weapon.ToString();
    }
}