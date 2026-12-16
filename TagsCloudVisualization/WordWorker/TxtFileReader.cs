using TagsCloudVisualization.WordWorker.Abstraction;

namespace TagsCloudVisualization.WordWorker
{
    internal class TxtFileReader : IFileReader
    {
        public string Read(string filePath)
        {
            return File.ReadAllText(filePath);
        }
    }
}
