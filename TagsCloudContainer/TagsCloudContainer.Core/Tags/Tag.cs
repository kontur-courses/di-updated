using System.Drawing;

namespace TagsCloudContainer.Core.Tags;

public sealed record Tag(string Word, int Frequency, float FontSize, Rectangle Bounds);
