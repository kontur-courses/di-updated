using TagsCloudVisualization.WordWorker.Abstraction;

namespace TagsCloudVisualization.WordWorker
{
    internal class TxtFileReader : IFileFormatReader
    {
        public IReadOnlyCollection<string> SupportedExtensions { get; } = [".txt"];

        public string Read(string filePath)
        {
            return File.ReadAllText(filePath);
        }
    }
}
