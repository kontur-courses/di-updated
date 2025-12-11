using System.Drawing;
using System.Drawing.Imaging;

namespace TagCloud;

public record PictureSettings
{
    public int Width { get; init; } = 400;
    public int Height { get; init; } = 400;
    
    public Color TextColor { get; init; } = Color.Black;
    
    public Color BackgroundColor { get; init; } = Color.AliceBlue;

    public Font FontFamily { get; init; } = default;
    public ImageFormat ImageFormat { get; init; } = ImageFormat.Png;
}