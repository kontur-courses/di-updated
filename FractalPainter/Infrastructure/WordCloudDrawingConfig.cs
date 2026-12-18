using System.Drawing;

namespace FractalPainting.Infrastructure;

public record WordCloudDrawingConfig(
    int MinWordSizePt,
    int MaxWordSizePt,
    Size ImageSize,
    Color RectangleColor,
    Color BackgroundColor,
    string FontFamily,
    int Spacing);