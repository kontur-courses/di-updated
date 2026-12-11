using SixLabors.ImageSharp;

namespace TagsCloud.Rendering;

public record ImageSettings(int Padding, Color Background);

public record TagSettings(string FontFamily, int MinSize, int MaxSize, int TagGap);