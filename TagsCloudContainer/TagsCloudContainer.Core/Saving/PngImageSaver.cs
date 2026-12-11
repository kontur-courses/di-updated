using System.Drawing.Imaging;

namespace TagsCloudContainer.Core.Saving;

public sealed class PngImageSaver : FormatImageSaver
{
    public PngImageSaver()
        : base(ImageFormat.Png, ".png")
    {
    }
}
