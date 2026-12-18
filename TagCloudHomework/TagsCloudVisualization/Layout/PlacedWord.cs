using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Слово с размером шрифта и границами в облаке.
/// </summary>
public sealed record PlacedWord(string Text, float FontSize, Rectangle Bounds);
