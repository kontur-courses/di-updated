namespace TagsCloud.Core.Models;

public sealed record TextAnalysisSettings(
    string InputFilePath,
    string ExtractionMode = "lines")
{
    public bool UseDefaultBoringWords { get; init; } = true;
    public IReadOnlyCollection<string> AdditionalBoringWords { get; init; } = [];
    public IReadOnlyCollection<string> ExcludedBoringWords { get; init; } = [];
    public IReadOnlySet<PartOfSpeech>? AllowedPartsOfSpeech { get; init; }
    public IReadOnlyDictionary<string, string> FilterParameters { get; init; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
}
