using System.Drawing.Imaging;

namespace TagsCloudContainer.Core.Saving;

public sealed class JpegImageSaver : FormatImageSaver
{
    public JpegImageSaver()
        : base(ImageFormat.Jpeg, ".jpg", ".jpeg")
    {
    }
}
