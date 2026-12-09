using System.Drawing.Imaging;

namespace TagsCloudContainer.Core.Saving;

public sealed class BmpImageSaver : FormatImageSaver
{
    public BmpImageSaver()
        : base(ImageFormat.Bmp, ".bmp")
    {
    }
}
