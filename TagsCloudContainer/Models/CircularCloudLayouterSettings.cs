namespace TagsCloudContainer.Models;

public sealed record CircularCloudLayouterSettings
{
    public int ImageWidth { get; init; }
    public int ImageHeight { get; init; }
    public double SpiralStep { get; init; }
    public double RadiusOffset { get; init; }
    public int Indent { get; init; }
}
