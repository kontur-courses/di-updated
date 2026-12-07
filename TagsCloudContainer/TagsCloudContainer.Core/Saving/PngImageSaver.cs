using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudContainer.Core.Saving;

public sealed class PngImageSaver : IImageSaver
{
    private const string Extension = ".png";

    public bool CanSave(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        return string.Equals(Path.GetExtension(filePath), Extension, StringComparison.OrdinalIgnoreCase);
    }

    public void Save(Image image, string filePath)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath))!;
        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException($"Directory '{directory}' not found");

        image.Save(filePath, ImageFormat.Png);
    }
}
