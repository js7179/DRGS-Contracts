namespace Imaging.Tests;

internal static class Base
{
    internal static Stream GetResourceStream(string folderName, string imageName)
    {
        var assembly = typeof(BorderWalkerTests).Assembly;
        string suffix = $".TestImages.{folderName}.{imageName}.png";

        var resourceName =
            assembly.GetManifestResourceNames()
                .SingleOrDefault(resourceName => resourceName.EndsWith(suffix, StringComparison.Ordinal)) ??
            throw new InvalidOperationException($"Could not find embedded resource matching suffix '{suffix}'.");

        return assembly.GetManifestResourceStream(resourceName)
               ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' could not be opened.");
    }
}