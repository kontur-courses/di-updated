using SixLabors.ImageSharp;

namespace TagsCloud.Rendering;

public record Tag(string Word, Rectangle Bounds, int FontSize, Point GlyphOffset);
