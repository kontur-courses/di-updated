using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudContainer.Models;

public sealed record TagCloudSettings
{
    public string FontFamily { get; init; }
    public int MinFontSize { get; init; }
    public int MaxFontSize { get; init; }
    public int ImageWidth { get; init; }
    public int ImageHeight { get; init; }
    public ImageFormat ImageFormat { get; init; }
    public Color BackgroundColor { get; init; }
    public Color TextColor { get; init; }
    public double SpiralStep { get; init; }
    public double RadiusOffset { get; init; }
    public int Indent { get; init; }
    public string OutputFileName { get; init; }
}
