using System.Drawing;
using System.Drawing.Imaging;

namespace TagCloud;

public abstract record PictureSettings
{
    public int Width { get; init; }
    public int Height { get; init; }
    
    public Color TextColor { get; init; }
    
    public Color BackgroundColor { get; init; }
    
    public Font FontFamily { get; init; }
    
    public ImageFormat ImageFormat { get; init; }
}