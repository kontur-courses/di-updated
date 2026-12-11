namespace TagsCloudContainer.Core.Generation;

public sealed record TagCloudRequest
{
    public string InputPath { get; }
    public string OutputPath { get; }
    public TagCloudSettings Settings { get; }

    public TagCloudRequest(string inputPath, string outputPath, TagCloudSettings settings)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        ArgumentNullException.ThrowIfNull(settings);

        InputPath = inputPath;
        OutputPath = outputPath;
        Settings = settings;
    }
}
