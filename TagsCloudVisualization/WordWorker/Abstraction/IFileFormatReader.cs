namespace TagsCloudVisualization.WordWorker.Abstraction
{
    public interface IFileFormatReader
    {
        IReadOnlyCollection<string> SupportedExtensions { get; }

        string Read(string filePath);
    }
}
