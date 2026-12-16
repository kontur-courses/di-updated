using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudContainer.Models;

public sealed record TagCloudSaverSettings
{
    public string FontFamily { get; init; }
    public int ImageWidth { get; init; }
    public int ImageHeight { get; init; }
    public Color BackgroundColor { get; init; }
    public Color TextColor { get; init; }
    public string OutputFilePath { get; init; }
    public string OutputFileName { get; init; }
    public ImageFormat ImageFormat { get; init; }
}
