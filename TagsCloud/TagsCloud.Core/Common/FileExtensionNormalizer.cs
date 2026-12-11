namespace TagsCloud.Core.Common;

internal static class FileExtensionNormalizer
{
    public static string Normalize(string extension)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(extension);
        var stripped = extension.Trim().TrimStart('.');
        ArgumentException.ThrowIfNullOrWhiteSpace(stripped);
        return "." + stripped;
    }
}
