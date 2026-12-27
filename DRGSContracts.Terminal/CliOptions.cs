using System.CommandLine;
using System.CommandLine.Parsing;
using System.Globalization;
using ImageMagick;

namespace DRGSContracts.Terminal;

/// <summary>
/// Helper class that returns the possible <see cref="System.CommandLine.Option" /> that should
/// be attached to a <see cref="System.CommandLine.RootCommand" />
/// </summary>
internal static class CliOptions
{
    private static readonly Option<int> GpuIndexOption = new("--gpu-index", "-g")
    {
        Description = "Which GPU that is available should be used for display capturing",
        DefaultValueFactory = _ => 0
    };
    private static readonly Option<int> DisplayIndexOption = new("--display-index", "-d")
    {
        Description = "What display to capture under the specified GPU",
        DefaultValueFactory = _ => 0
    };
    private static readonly Option<DirectoryInfo> OutputDirectoryOption = new("--output-folder", "-o")
    {
        Description = "Where the screengrabs for VC/LOs go for further processing",
        DefaultValueFactory = _ => new DirectoryInfo(Directory.GetCurrentDirectory()),
    };
    private static readonly Option<int> WalkStartXOption = new("--walk-start-x")
    {
        Description = "The starting value of the x-coordinate where to initiate the border walk, defaulted to 1187 on a 16:9 1080p screen",
        DefaultValueFactory = _ => 1187
    };
    private static readonly Option<int> WalkStartYOption = new("--walk-start-y")
    {
        Description = "The starting value of the y-coordinate where to initiate the border walk, defaulted to 236 on a 16:9 1080p screen",
        DefaultValueFactory = _ => 236
    };
    private static readonly Option<IMagickColor<IMQuantumType>> WalkBorderColorOption = new("--walk-border-color") {
        Description = "The color of the panel border to walk as R,G, B, defaulted to 209,124,36",
        HelpName = "R,G,B",
        DefaultValueFactory = _ => MagickColor.FromRgb(209, 124, 36),
        CustomParser = ParseColor
    };
    private static readonly Option<Percentage> WalkToleranceOption = new("--walk-tolerance")
    {
        Description = "How much of a deviation from the border color is allowed before we conclude the search, defaulted to 5%",
        DefaultValueFactory = _ => new Percentage(5),
        CustomParser = result =>
        {
            if (result.Tokens is [var token]
                && double.TryParse(token.Value, CultureInfo.InvariantCulture, out double pct)
                && pct is >= 0 and <= 100)
            {
                return new Percentage(pct);
            }
            result.AddError("Tolerance must be a number from 0 to 100 inclusive");
            return default;
        }
    };
    private static readonly Option<int> CropStartXOption = new("--crop-start-x")
    {
        Description = "The top-left x-coordinate of where to initiate the crop, defaulted to 1185 on a 16:9 1080p screen",
        DefaultValueFactory = _ => 1185
    };
    private static readonly Option<int> CropStartYOption = new("--crop-start-y")
    {
        Description = "The top-left y-coordinate of where to initiate the crop, defaulted to 200 on a 16:9 1080p screen",
        DefaultValueFactory = _ => 200
    };
    private static readonly Option<int> CropEndXOption = new("--crop-end-x")
    {
        Description = "The bottom-right x-coordinate of where to conclude the crop, defaulted to 1734 on a 16:9 1080p screen",
        DefaultValueFactory = _ => 1734
    };
    
    /// <summary>
    /// Returns an immutable list of command-line arguments for the program in the form of
    /// a <see cref="System.CommandLine.Option" /> that should be attached to
    /// <see cref="System.CommandLine.RootCommand" />. For internal use only.
    /// </summary>
    /// <returns>Immutable list of <see cref="System.CommandLine.Option" /> to be attached</returns>
    internal static IReadOnlyList<Option> GetProgramOptions()
    {
        return
        [
            GpuIndexOption,
            DisplayIndexOption,
            OutputDirectoryOption,
            // Border walk parameters
            WalkStartXOption,
            WalkStartYOption,
            WalkBorderColorOption,
            WalkToleranceOption,
            CropStartXOption,
            CropStartYOption,
            CropEndXOption
        ];
    }

    private static MagickColor? ParseColor(ArgumentResult result)
    {
        string[] parts = result.Tokens.Count == 1
            ? result.Tokens[0].Value.Split(',', StringSplitOptions.TrimEntries)
            : [];

        if (parts.Length == 3
            && IMQuantumType.TryParse(parts[0], CultureInfo.InvariantCulture, out IMQuantumType r)
            && IMQuantumType.TryParse(parts[1], CultureInfo.InvariantCulture, out IMQuantumType g)
            && IMQuantumType.TryParse(parts[2], CultureInfo.InvariantCulture, out IMQuantumType b))
        {
            return MagickColor.FromRgb(r, g, b);
        }
        
        result.AddError("Color must be R,G,B with each value from 0 to 255");
        return null;
    }

    public static CropOptions ToScrapeOptions(ParseResult result) =>
        new(
            result.GetRequiredValue(WalkStartXOption), 
            result.GetRequiredValue(WalkStartYOption), 
            result.GetRequiredValue(WalkBorderColorOption),
            result.GetRequiredValue(WalkToleranceOption),
            result.GetRequiredValue(CropStartXOption),
            result.GetRequiredValue(CropStartYOption),
            result.GetRequiredValue(CropEndXOption),
            result.GetRequiredValue(OutputDirectoryOption)
        );
}

public sealed record CropOptions(int WalkStartX,
    int WalkStartY, 
    IMagickColor<IMQuantumType> WalkBorderColor,
    Percentage WalkTolerance, 
    int CropStartX,
    int CropStartY,
    int CropEndX,
    DirectoryInfo OutputDirectory);
    