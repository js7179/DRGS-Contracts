namespace DRGSContracts.Domain;

public enum MissionType
{
    VanguardContract = 1,
    LethalOperation = 7
}

public static class MissionTypeExtensions
{
    private const string VanguardExif = "Vanguard";
    private const string LethalExif = "Lethal";

    extension(MissionType missionType)
    {
        public string ExifValue => missionType switch
        {
            MissionType.VanguardContract => VanguardExif,
            MissionType.LethalOperation => LethalExif,
            _ => throw new ArgumentOutOfRangeException(nameof(missionType), missionType, null)
        };

        public static MissionType FromExifValue(string value) => value switch
        {
            VanguardExif => MissionType.VanguardContract,
            LethalExif => MissionType.LethalOperation,
            _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
        };
    }
}