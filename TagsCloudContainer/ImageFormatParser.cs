using System.Drawing.Imaging;
using System.Runtime.Versioning;

namespace TagsCloudContainer;

[SupportedOSPlatform("windows")]
public static class ImageFormatParser
{
    private static readonly Dictionary<string, ImageFormat> Formats = new(StringComparer.OrdinalIgnoreCase)
    {
        { "memorybmp", ImageFormat.MemoryBmp },
        { "bmp",  ImageFormat.Bmp },
        { "emf",  ImageFormat.Emf },
        { "wmf",  ImageFormat.Wmf },
        { "jpg",  ImageFormat.Jpeg },
        { "jpeg", ImageFormat.Jpeg },
        { "png",  ImageFormat.Png },
        { "gif",  ImageFormat.Gif },
        { "tiff", ImageFormat.Tiff },
        { "tif",  ImageFormat.Tiff },
        { "exif", ImageFormat.Exif },
        { "icon", ImageFormat.Icon },
        { "ico",  ImageFormat.Icon },
        { "heif", ImageFormat.Heif },
        { "webp", ImageFormat.Webp }
    };

    public static bool TryParse(string text, out ImageFormat format)
        => Formats.TryGetValue(text, out format!);

    public static string GetSupportedFormats()
        => string.Join(", ", Formats.Keys);

    public static string[] GetSupportedFormatsArray()
    {
        return Formats.Keys.ToArray();
    }
}
