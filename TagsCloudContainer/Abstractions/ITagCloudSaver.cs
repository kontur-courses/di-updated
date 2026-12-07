using System.Drawing;
using System.Drawing.Imaging;
using TagsCloudContainer.Models;

namespace TagsCloudContainer.Abstractions;

public interface ITagCloudSaver
{
    public Bitmap Render(RectangledWord[] tagCloud, string fontFamily, int width, int height, Color bgColor, Color textColor);
    public void Save(RectangledWord[] tagCloud, string fontFamily, string outputPath, string name, ImageFormat format, int width, int height, Color bgColor, Color textColor);
}
