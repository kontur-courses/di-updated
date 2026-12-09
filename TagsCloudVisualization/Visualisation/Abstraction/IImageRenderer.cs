using System.Drawing;

public interface IImageRenderer
{
    Image Render(IDictionary<string, (Rectangle Rect, Font Font)> layout, IColoringStrategy coloring);
}
