using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudVisualization.WordWorker.Abstraction
{
    public interface IWordFrequencyCounter
    {
        IEnumerable<WordFrequency> Count(IEnumerable<string> words);
    }
}
