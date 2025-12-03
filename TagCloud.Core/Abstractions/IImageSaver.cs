using System.Drawing;

namespace TagCloud.Abstractions;

public interface IImageSaver
{
    void Save(Bitmap image, string path);
}
