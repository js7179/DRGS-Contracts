using System.Globalization;
using DRGSContracts.Domain;
using ImageMagick;

namespace DRGSContracts.Imaging;

/// <summary>
/// Reads and writes the <see href="https://exiftool.org/TagNames/EXIF.html">EXIF data</see> describing a contract screenshot
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item><c>ImageDescription</c>: stores the mission type and start date, as <c>type;yyyy:MM:dd</c>.</item>
/// <item><c>DateTimeOriginal</c>: scraped-at time, as <c>yyyy:MM:dd HH:mm:ss</c>.</item>
/// <item><c>OffsetTimeOriginal</c>: its UTC offset of the scraped-at time (often set to <c>+00:00</c>).</item>
/// </list>
/// </remarks>
public static class ContractExif
{
    private const char Delimiter = ';';
    private const string MissionDateFormat = @"yyyy\:MM\:dd";
    private const string TimestampFormat = "yyyy:MM:dd HH:mm:ss";
    private const string OffsetFormat = "zzz";
    
    /// <summary>Reads contract metadata from an image file</summary>
    /// <param name="file">The file to read the EXIF data for to retrieve contract metadata</param>
    /// <returns>The metadata of the contract associated with this screenshot</returns>
    /// <exception cref="InvalidDataException">The EXIF data is missing or malformed.</exception>
    /// <exception cref="MagickException">Magick.NET cannot read the image.</exception>
    public static ContractImageMetadata ReadMetadata(FileInfo file)
    {
        using var image = new MagickImage();
        image.Ping(file);
        
        var exif = image.GetExifProfile()
                   ?? throw new InvalidDataException($"{file.Name} has no EXIF profile.");
        
        string exifDescription = exif.GetValue(ExifTag.ImageDescription)?.Value
                                 ?? throw new InvalidDataException($"{file.Name} has no ImageDescription within the EXIF profile.");
        
        string exifDateTimeOriginal = exif.GetValue(ExifTag.DateTimeOriginal)?.Value
                                      ?? throw new InvalidDataException($"{file.Name} has no DateTimeOriginal within the EXIF profile.");
        string exifOffsetTimeOriginal = exif.GetValue(ExifTag.OffsetTimeOriginal)?.Value
                                        ?? throw new InvalidDataException($"{file.Name} has no OffsetTimeOriginal within the EXIF profile.");

        if (!DateTimeOffset.TryParseExact(
                $"{exifDateTimeOriginal} {exifOffsetTimeOriginal}", $"{TimestampFormat} {OffsetFormat}",
                CultureInfo.InvariantCulture, DateTimeStyles.None,
                out var scrapedAt))
        {
            throw new InvalidDataException($"{file.Name} has an invalid scraped-at timestamp " +
                                           $"(DateTimeOriginal='{exifDateTimeOriginal}', OffsetTimeOriginal='{exifOffsetTimeOriginal}').");
        }

        string[] tokens = exifDescription.Split(Delimiter, StringSplitOptions.TrimEntries);
        if (tokens.Length != 2)
        {
            throw new InvalidDataException($"{file.Name} has an invalid ImageDescription format. " +
                                           $"Expected 'MissionType{Delimiter}{MissionDateFormat}', but got '{exifDescription}'.");
        }

        MissionType missionType;
        try
        {
            missionType = MissionType.FromExifValue(tokens[0]);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            throw new InvalidDataException($"{file.Name} has an unknown mission type '{tokens[0]}' in ImageDescription.");
        }
        if (!DateOnly.TryParseExact(
                tokens[1], MissionDateFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None,
                out var missionDate))
        {
            throw new InvalidDataException(
                $"{file.Name}'s mission date format does not match expected format ('{MissionDateFormat}'). Got '{tokens[1]}'");
        }
        
        return new ContractImageMetadata(missionType, missionDate, scrapedAt);
    }
    
    /// <summary>Builds an EXIF profile with the given contract metadata</summary>
    /// <param name="metadata">The metadata of the contract, including its type, start date, and scraped-at timestamp</param>
    /// <returns>The EXIF profile to pass into <see cref="MagickImage.SetProfile(IImageProfile)"/> before writing contract screenshot to disk</returns>
    public static ExifProfile BuildProfile(ContractImageMetadata metadata)
    {
        var scrapedAt = metadata.ScrapedAt.ToUniversalTime();
        string missionDate = metadata.MissionStartDate.ToString(MissionDateFormat, CultureInfo.InvariantCulture);
        string missionTypeExif = metadata.MissionType.ExifValue;
        
        var profile = new ExifProfile();
        profile.SetValue(ExifTag.DateTimeOriginal, scrapedAt.ToString(TimestampFormat, CultureInfo.InvariantCulture));
        profile.SetValue(ExifTag.OffsetTimeOriginal, scrapedAt.ToString(OffsetFormat, CultureInfo.InvariantCulture));
        profile.SetValue(ExifTag.ImageDescription, $"{missionTypeExif}{Delimiter}{missionDate}");

        return profile;
    }
}

public sealed record ContractImageMetadata(MissionType MissionType, DateOnly MissionStartDate, DateTimeOffset ScrapedAt);