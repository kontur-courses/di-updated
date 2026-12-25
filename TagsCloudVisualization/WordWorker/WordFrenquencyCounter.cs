using TagsCloudVisualization.WordWorker.Abstraction;
using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudVisualization.WordWorker
{
    public class WordFrequencyCounter : IWordFrequencyCounter
    {
        public IEnumerable<WordFrequency> CountAndSorting(IEnumerable<string> words) =>
            words.GroupBy(word => word)
                 .Select(group => new WordFrequency(group.Key, group.Count()))
                 .OrderByDescending(f => f.Frequency)
                 .ThenBy(f => f.Word, StringComparer.Ordinal);
    }
}
