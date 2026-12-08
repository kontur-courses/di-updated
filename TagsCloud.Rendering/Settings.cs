using SixLabors.ImageSharp;

namespace TagsCloud.Rendering;

public record ImageSettings(int Padding, Color Background);

public record FontSettings(string Family, int MinSize, int MaxSize);