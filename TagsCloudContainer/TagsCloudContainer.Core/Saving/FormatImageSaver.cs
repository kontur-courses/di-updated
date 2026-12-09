using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudContainer.Core.Saving;

public abstract class FormatImageSaver : IImageSaver
{
    private readonly ImageFormat format;
    private readonly IReadOnlyList<string> extensions;

    protected FormatImageSaver(ImageFormat format, params string[] extensions)
    {
        this.format = format;
        this.extensions = extensions;
    }

    public bool CanSave(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var extension = Path.GetExtension(filePath);
        return extensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    public void Save(Image image, string filePath)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath))!;
        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException($"Directory '{directory}' not found");

        image.Save(filePath, format);
    }
}
