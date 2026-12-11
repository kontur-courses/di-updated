namespace TagsCloud.Core;

public interface ICloudCapabilities
{
    IReadOnlyCollection<string> InputExtensions { get; }
    IReadOnlyCollection<string> ExtractionModes { get; }
    IReadOnlyCollection<string> LayoutAlgorithms { get; }
    IReadOnlyCollection<string> ColoringStrategies { get; }
    IReadOnlyCollection<string> OutputFormats { get; }
}
