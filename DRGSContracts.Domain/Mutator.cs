using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization;

namespace DRGSContracts.Domain;

[ExcludeFromCodeCoverage]
public sealed class MutatorInfoAttribute(string name, string description, bool isPositive) : Attribute
{
    public bool IsPositive { get; } = isPositive;
    public string Name { get; } = name;
    public string Description { get; } = description;
}

[JsonConverter(typeof(JsonStringEnumConverter<Mutator>))]
public enum Mutator
{
    [MutatorInfo("Big Brain", "+20% XP Gain", true)]
    [JsonStringEnumMemberName("bigBrain")]
    BigBrain,

    [MutatorInfo("Eagle Eyes", "+30% Critical Chance", true)]
    [JsonStringEnumMemberName("eagleEyes")]
    EagleEyes,

    [MutatorInfo("Fully Magnetized", "Spawns a magnet in each stage", true)]
    [JsonStringEnumMemberName("fullyMagnetized")]
    FullyMagnetized,

    [MutatorInfo("Generalist", "-50 Luck, +75% XP Gain", true)]
    [JsonStringEnumMemberName("generalist")]
    Generalist,

    [MutatorInfo("Gorgeous Beard", "+15 Luck", true)]
    [JsonStringEnumMemberName("gorgeousBeard")]
    GorgeousBeard,

    [MutatorInfo("Long Arms", "+75% Pickup Radius", true)]
    [JsonStringEnumMemberName("longArms")]
    LongArms,

    [MutatorInfo("Meta-Pods", "Supply Pod will open faster, Drop Pod will wait longer", true)]
    [JsonStringEnumMemberName("metaPods")]
    MetaPods,

    [MutatorInfo("Rich Deposits", "Spawns huge Nitra and Gold deposits", true)]
    [JsonStringEnumMemberName("richDeposits")]
    RichDeposits,

    [MutatorInfo("Rock and Stone", "Rocks and minerals are easier to mine", true)]
    [JsonStringEnumMemberName("rockAndStone")]
    RockAndStone,

    [MutatorInfo("Side Job", "You get an additional Secondary Objective", true)]
    [JsonStringEnumMemberName("sideJob")]
    SideJob,

    [MutatorInfo("Soft Minerals", "Minerals are easier to mine", true)]
    [JsonStringEnumMemberName("softMinerals")]
    SoftMinerals,

    [MutatorInfo("Specialist", "+25 Luck, Reduces the amount of choices when leveling up", true)]
    [JsonStringEnumMemberName("specialist")]
    Specialist,

    [MutatorInfo("Steel Bones", "+500% Max HP, -100% to all healing", true)]
    [JsonStringEnumMemberName("steelBones")]
    SteelBones,

    [MutatorInfo("Stim Packs", "+25% to all healing", true)]
    [JsonStringEnumMemberName("stimPacks")]
    StimPacks,

    [MutatorInfo("Strong Calves", "+10% Move Speed", true)]
    [JsonStringEnumMemberName("strongCalves")]
    StrongCalves,

    [MutatorInfo("Sugar Rush", "Spawns more Red Sugar that heals for more", true)]
    [JsonStringEnumMemberName("sugarRush")]
    SugarRush,

    [MutatorInfo("Thick Skin", "+30 Armor", true)]
    [JsonStringEnumMemberName("thickSkin")]
    ThickSkin,

    [MutatorInfo("Thin Atmosphere", "+25% Weapon Range", true)]
    [JsonStringEnumMemberName("thinAtmosphere")]
    ThinAtmosphere,

    [MutatorInfo("Ultracaf Pills", "+20% Move Speed, +20% Mining Speed", true)]
    [JsonStringEnumMemberName("ultracafPills")]
    UltracafPills,

    [MutatorInfo("Weakened Elites", "Elites: -20% HP, -20% DMG, -20% Speed", true)]
    [JsonStringEnumMemberName("weakenedElites")]
    WeakenedElites,

    [MutatorInfo("Weakened Enemies", "Enemies: -10% HP, -10% DMG, -10% Speed", true)]
    [JsonStringEnumMemberName("weakenedEnemies")]
    WeakenedEnemies,
    
    [MutatorInfo("Aerial Ectoplasm", "Spawns an unkillable ghost", false)]
    [JsonStringEnumMemberName("aerialEctoplasm")]
    AerialEctoplasm,

    [MutatorInfo("Bad Back", "-12% Move Speed", false)]
    [JsonStringEnumMemberName("badBack")]
    BadBack,

    [MutatorInfo("Beam Me Down", "-60% Weapon Range, -25% Lifetime", false)]
    [JsonStringEnumMemberName("beamMeDown")]
    BeamMeDown,

    [MutatorInfo("Big Bang", "Absurdly strong enemies, make them pop", false)]
    [JsonStringEnumMemberName("bigBang")]
    BigBang,

    [MutatorInfo("Bigger Bureaucracy", "Slower Supply Pod", false)]
    [JsonStringEnumMemberName("biggerBureaucracy")]
    BiggerBureaucracy,

    [MutatorInfo("Boosted Metabolism I", "Enemies: +10% Speed", false)]
    [JsonStringEnumMemberName("boostedMetabolism1")]
    BoostedMetabolism1,

    [MutatorInfo("Brutal Hangover", "-30% Mining Speed, -30% Move Speed", false)]
    [JsonStringEnumMemberName("brutalHangover")]
    BrutalHangover,

    [MutatorInfo("Bug Nest", "Spawn a few small cocoons around the map, -15% XP Gain", false)]
    [JsonStringEnumMemberName("bugNest")]
    BugNest,

    [MutatorInfo("Cheap Chemicals", "-25% Potency", false)]
    [JsonStringEnumMemberName("cheapChemicals")]
    CheapChemicals,

    [MutatorInfo("Clean Shaven", "-20 Luck", false)]
    [JsonStringEnumMemberName("cleanShaven")]
    CleanShaven,

    [MutatorInfo("Close Escape", "Spawns a wave when the Drop Pod is called", false)]
    [JsonStringEnumMemberName("closeEscape")]
    CloseEscape,

    [MutatorInfo("Cloth Armor", "-50% Armor", false)]
    [JsonStringEnumMemberName("clothArmor")]
    ClothArmor,

    [MutatorInfo("Combined Reload", "All your weapons reload together\n+20% Reload Speed", false)]
    [JsonStringEnumMemberName("combinedReload")]
    CombinedReload,

    [MutatorInfo("Dark Caves", "Reduced visibility", false)]
    [JsonStringEnumMemberName("darkCaves")]
    DarkCaves,

    [MutatorInfo("Death Roar", "Spawns a wave when Elites are killed", false)]
    [JsonStringEnumMemberName("deathRoar")]
    DeathRoar,

    [MutatorInfo("Deep Vibrations", "Spawns a wave when the Supply Pod is called", false)]
    [JsonStringEnumMemberName("deepVibrations")]
    DeepVibrations,

    [MutatorInfo("Deepstrain Dreadnought", "Dreadnought: +50% HP, +50% Speed", false)]
    [JsonStringEnumMemberName("deepstrainDreadnought")]
    DeepstrainDreadnought,

    [MutatorInfo("Dense Atmosphere", "-25% Weapon Range", false)]
    [JsonStringEnumMemberName("denseAtmosphere")]
    DenseAtmosphere,

    [MutatorInfo("Drunk Mission Control", "Supply Pod will complete slower, Drop Pod will leave sooner", false)]
    [JsonStringEnumMemberName("drunkMissionControl")]
    DrunkMissionControl,

    [MutatorInfo("Enhanced Pheromones I", "Enemies: +5% HP, +5% DMG, +2% Speed", false)]
    [JsonStringEnumMemberName("enhancedPheromones1")]
    EnhancedPheromones1,

    [MutatorInfo("Enhanced Pheromones II", "Enemies: +10% HP, +10% DMG, +5% Speed", false)]
    [JsonStringEnumMemberName("enhancedPheromones2")]
    EnhancedPheromones2,

    [MutatorInfo("Enhanced Pheromones III", "Enemies: +15% HP, +15% DMG, +10% Speed", false)]
    [JsonStringEnumMemberName("enhancedPheromones3")]
    EnhancedPheromones3,

    [MutatorInfo("Exploder Nest", "Spawns Mini Exploders", false)]
    [JsonStringEnumMemberName("exploderNest")]
    ExploderNest,

    [MutatorInfo("Faulty Rounds", "Weapons sometimes jam", false)]
    [JsonStringEnumMemberName("faultyRounds")]
    FaultyRounds,

    [MutatorInfo("Glass Bones", "-20% Max HP", false)]
    [JsonStringEnumMemberName("glassBones")]
    GlassBones,

    [MutatorInfo("Gold Mites", "No gold spawns", false)]
    [JsonStringEnumMemberName("goldMites")]
    GoldMites,

    [MutatorInfo("Greenbeard Classic", "-20% Move Speed, -30% Max HP", false)]
    [JsonStringEnumMemberName("greenbeardClassic")]
    GreenbeardClassic,

    [MutatorInfo("Hard Green Icicles", "Green icicles deal 50% more damage, but are harder to mine", false)]
    [JsonStringEnumMemberName("hardGreenIcicles")]
    HardGreenIcicles,

    [MutatorInfo("Hard Green Icicles II", "Green icicles deal 100% more damage, but are easier to trigger", false)]
    [JsonStringEnumMemberName("hardGreenIcicles2")]
    HardGreenIcicles2,

    [MutatorInfo("Hardened Carapace I", "Enemies: +10% HP", false)]
    [JsonStringEnumMemberName("hardenedCarapace1")]
    HardenedCarapace1,

    [MutatorInfo("Hardened Carapace II", "Enemies: +20% HP", false)]
    [JsonStringEnumMemberName("hardenedCarapace2")]
    HardenedCarapace2,

    [MutatorInfo("Hardened Carapace III", "Enemies: +30% HP", false)]
    [JsonStringEnumMemberName("hardenedCarapace3")]
    HardenedCarapace3,

    [MutatorInfo("Hell in a Shell", "Spawns an unkillable ghost", false)]
    [JsonStringEnumMemberName("hellInAShell")]
    HellInAShell,

    [MutatorInfo("Hot Landing Zone", "Spawn a wave at the start of the stage", false)]
    [JsonStringEnumMemberName("hotLandingZone")]
    HotLandingZone,

    [MutatorInfo("Hot Lava", "Increase the damage of lava", false)]
    [JsonStringEnumMemberName("hotLava")]
    HotLava,

    [MutatorInfo("Hot Lava II", "Increase the damage of lava", false)]
    [JsonStringEnumMemberName("hotLava2")]
    HotLava2,

    [MutatorInfo("Hyper Mini Elites", "Mini Elites: +30% Speed", false)]
    [JsonStringEnumMemberName("hyperMiniElites")]
    HyperMiniElites,
    
    [MutatorInfo("Increased Demand", "Increases shop prices by 25%", false)]
    [JsonStringEnumMemberName("increasedDemand")]
    IncreasedDemand,

    [MutatorInfo("Just Pick One", "You only have one choice", false)]
    [JsonStringEnumMemberName("justPickOne")]
    JustPickOne,

    [MutatorInfo("Low Inventory", "Reduces the amount of upgrade choices in the shop by 2", false)]
    [JsonStringEnumMemberName("lowInventory")]
    LowInventory,

    [MutatorInfo("Low Supplies", "Reduces the amount of choices when getting supplies", false)]
    [JsonStringEnumMemberName("lowSupplies")]
    LowSupplies,

    [MutatorInfo("Mind Webs", "-40% XP Gain, Spawns cocoon across the stage", false)]
    [JsonStringEnumMemberName("mindWebs")]
    MindWebs,

    [MutatorInfo("Miner's Lung", "-100% Life Regen", false)]
    [JsonStringEnumMemberName("minersLung")]
    MinersLung,

    [MutatorInfo("Mite Infestation", "Less Gold and Nitra", false)]
    [JsonStringEnumMemberName("miteInfestation")]
    MiteInfestation,

    [MutatorInfo("Near Sighted", "-40% Critical Chance", false)]
    [JsonStringEnumMemberName("nearSighted")]
    NearSighted,

    [MutatorInfo("Nitra Mites", "No Nitra spawns", false)]
    [JsonStringEnumMemberName("nitraMites")]
    NitraMites,

    [MutatorInfo("NL Omega Pheromones", "Enemies: +50% HP, +30% DMG, +15% Speed", false)]
    [JsonStringEnumMemberName("nLOmegaPheromones")]
    NLOmegaPheromones,

    [MutatorInfo("Nothing Lasts Forever", "-70% Lifetime", false)]
    [JsonStringEnumMemberName("nothingLastsForever")]
    NothingLastsForever,

    [MutatorInfo("Old One Eye", "Spawns an unkillable ghost", false)]
    [JsonStringEnumMemberName("oldOneEye")]
    OldOneEye,

    [MutatorInfo("Omega Elites", "Elites: +50% HP, +33% DMG, +25% Speed", false)]
    [JsonStringEnumMemberName("omegaElites")]
    OmegaElites,

    [MutatorInfo("Omega Exploders", "Spawn dangerous Exploders", false)]
    [JsonStringEnumMemberName("omegaExploders")]
    OmegaExploders,

    [MutatorInfo("Omega Grunts", "Grunts: +30% HP, +30% DMG, +25% Speed", false)]
    [JsonStringEnumMemberName("omegaGrunts")]
    OmegaGrunts,

    [MutatorInfo("Omega Mactera Swarm", "Spawn dangerous Macteras", false)]
    [JsonStringEnumMemberName("omegaMacteraSwarm")]
    OmegaMacteraSwarm,

    [MutatorInfo("Omega Mini Elites", "Mini Elites: +50% HP, +33% DMG, +25% Speed", false)]
    [JsonStringEnumMemberName("omegaMiniElites")]
    OmegaMiniElites,

    [MutatorInfo("Omega Praetorians", "Spawn dangerous Praetorians", false)]
    [JsonStringEnumMemberName("omegaPraetorians")]
    OmegaPraetorians,

    [MutatorInfo("Omega Q'ronar Younglings", "Q'ronar Youngling: +250% HP, +25% Speed", false)]
    [JsonStringEnumMemberName("omegaQronarYounglings")]
    OmegaQronarYounglings,

    [MutatorInfo("Omega Slashers", "Slashers: Spawn dangerous Slashers", false)]
    [JsonStringEnumMemberName("omegaSlashers")]
    OmegaSlashers,

    [MutatorInfo("Omega Stabber Vines", "Stabber Vines: +100% HP, +250% DMG", false)]
    [JsonStringEnumMemberName("omegaStabberVines")]
    OmegaStabberVines,

    [MutatorInfo("Price Gouging", "Increases shop prices by 50%", false)]
    [JsonStringEnumMemberName("priceGouging")]
    PriceGouging,

    [MutatorInfo("Q'ronar Nest", "Spawn Q'ronar Younglings", false)]
    [JsonStringEnumMemberName("qronarNest")]
    QronarNest,

    [MutatorInfo("Rock Hard", "Rocks are harder to mine", false)]
    [JsonStringEnumMemberName("rockHard")]
    RockHard,

    [MutatorInfo("Rotten Sugar", "Red Sugar doesn't heal", false)]
    [JsonStringEnumMemberName("rottenSugar")]
    RottenSugar,

    [MutatorInfo("Rush of the Swarm", "Enemies: +45% Speed", false)]
    [JsonStringEnumMemberName("rushOfTheSwarm")]
    RushOfTheSwarm,

    [MutatorInfo("Sausage Fingers", "-20% Reload Speed", false)]
    [JsonStringEnumMemberName("sausageFingers")]
    SausageFingers,

    [MutatorInfo("Serrated Claws I", "Enemies: +10% DMG", false)]
    [JsonStringEnumMemberName("serratedClaws1")]
    SerratedClaws1,

    [MutatorInfo("Serrated Claws II", "Enemies: +20% DMG", false)]
    [JsonStringEnumMemberName("serratedClaws2")]
    SerratedClaws2,

    [MutatorInfo("Serrated Claws III", "Enemies: +30% DMG", false)]
    [JsonStringEnumMemberName("serratedClaws3")]
    SerratedClaws3,

    [MutatorInfo("Short Arms", "-35% Pickup Radius", false)]
    [JsonStringEnumMemberName("shortArms")]
    ShortArms,

    [MutatorInfo("Slow Healer", "-75% to all healing", false)]
    [JsonStringEnumMemberName("slowHealer")]
    SlowHealer,

    [MutatorInfo("Sore Knees", "-8% Move Speed", false)]
    [JsonStringEnumMemberName("soreKnees")]
    SoreKnees,

    [MutatorInfo("Starved for Choice", "Reduces the amount of choices when leveling up", false)]
    [JsonStringEnumMemberName("starvedForChoice")]
    StarvedForChoice,

    [MutatorInfo("Swarm Guard", "Spawn an elite at the start of the stage", false)]
    [JsonStringEnumMemberName("swarmGuard")]
    SwarmGuard,

    [MutatorInfo("The Bad Mix", "-90% Potency, -30% Weapon Range", false)]
    [JsonStringEnumMemberName("theBadMix")]
    TheBadMix,

    [MutatorInfo("The Floor is Lava", "Increases the amount of lava", false)]
    [JsonStringEnumMemberName("theFloorIsLava")]
    TheFloorIsLava,

    [MutatorInfo("The Tickler", "Spawns an unkillable ghost", false)]
    [JsonStringEnumMemberName("theTickler")]
    TheTickler,

    [MutatorInfo("This is Bat Country", "Don't look up", false)]
    [JsonStringEnumMemberName("thisIsBatCountry")]
    ThisIsBatCountry,

    [MutatorInfo("Totally Not Haz 6", "Enemies: +50% HP, +30% DMG, +15% Speed", false)]
    [JsonStringEnumMemberName("totallyNotHaz6")]
    TotallyNotHaz6,

    [MutatorInfo("Toxic Fumes", "Take 2.5% Max HP damage every 10 seconds", false)]
    [JsonStringEnumMemberName("toxicFumes")]
    ToxicFumes,

    [MutatorInfo("Weak Signal", "Your minimap is less reliable", false)]
    [JsonStringEnumMemberName("weakSignal")]
    WeakSignal,

    [MutatorInfo("Wild Growth", "Increases the amount of regenerating vines", false)]
    [JsonStringEnumMemberName("wildGrowth")]
    WildGrowth,
}

[ExcludeFromCodeCoverage]
public static class MutatorExtensions
{
    extension(Mutator mutator)
    {
        /// <summary>
        /// Human-readable name for the mutator, for display on frontends
        /// </summary>
        public string Name =>
            typeof(Mutator).GetMember(mutator.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<MutatorInfoAttribute>()?.Name ?? mutator.ToString();
        
        /// <summary>
        /// Human-readable description for the mutator, for display on frontends
        /// </summary>
        public string Description =>
            typeof(Mutator).GetMember(mutator.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<MutatorInfoAttribute>()?.Description ?? string.Empty;
        
        /// <summary>
        /// Whether this mutator is positive or negative
        /// </summary>
        public bool IsPositiveMutator =>
            typeof(Mutator).GetMember(mutator.ToString())
                .FirstOrDefault()?
                .GetCustomAttribute<MutatorInfoAttribute>()?.IsPositive ?? false;
    }
}