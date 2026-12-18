using TagsCloudVisualization.Words.Interfaces;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Words;

public class FrequencyCounter
{
    private readonly IWordParser parser;
    private readonly IWordFilter filter;

    public FrequencyCounter(IWordParser parser, IWordFilter filter)
    {
        this.parser = parser ?? throw new ArgumentNullException(nameof(parser));
        this.filter = filter ?? throw new ArgumentNullException(nameof(filter));
    }

    public IReadOnlyList<WordFrequency> Count(string path)
    {
        var result = parser.Parse(path)
            .Where(filter.IsKeep)
            .GroupBy(word => word)
            .Select(group => new WordFrequency(group.Key, group.Count()))
            .OrderByDescending(frequency => frequency.Count)
            .ToList();

        return result;
    }
}