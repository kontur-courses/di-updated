using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization.Text;

/// <summary>
/// Считает, сколько раз встретилось каждое слово
/// </summary>
public sealed class WordCounter(IEnumerable<IWordProcessor> processors)
{
    /// <summary>
    /// Сначала берём самые частые слова, чтобы они оказались ближе к центру
    /// </summary>
    public (string Word, int Count)[] Count(IEnumerable<string> words, CloudConfig config)
    {
        foreach (var processor in processors)
        {
            words = processor.Process(words, config);
        }

        return words.GroupBy(word => word)
            .Select(group => (Word: group.Key, Count: group.Count()))
            .OrderByDescending(pair => pair.Count)
            .ToArray();
    }
}