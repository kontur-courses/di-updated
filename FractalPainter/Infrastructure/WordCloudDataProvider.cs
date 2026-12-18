using FractalPainting.Abstractions;
using FractalPainting.Domain;

namespace FractalPainting.Infrastructure;

/// <summary>
/// Обрабатывает входной файл и генерирует список слов с размерами
/// </summary>
public class WordCloudDataProvider(
    IFileReader fileReader,
    FileTextProcessor fileTextProcessor,
    IWordStatisticsProvider wordStatisticsProvider)
{
    public List<SizedWord> ProcessFileToWordsWithSize(
        string inputWordsPath, int minWordSizePt, int maxWordSizePt)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
            minWordSizePt, 0, nameof(minWordSizePt));
    
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
            maxWordSizePt, 0, nameof(maxWordSizePt));
    
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            minWordSizePt, maxWordSizePt, nameof(minWordSizePt));
        
        var lines = fileReader.ReadLines(inputWordsPath);
        var processedWords = fileTextProcessor.Process(lines);
        var topWords = wordStatisticsProvider.GetTopWords(processedWords, processedWords.Length);
        return GetWordsWithSize(topWords, minWordSizePt, maxWordSizePt);
    }
    
    private List<SizedWord> GetWordsWithSize(
        IEnumerable<KeyValuePair<string, int>> wordStatistics,
        int minWordSizePt,
        int maxWordSizePt)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
            minWordSizePt, 0, nameof(minWordSizePt));
    
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(
            maxWordSizePt, 0, nameof(maxWordSizePt));
    
        ArgumentOutOfRangeException.ThrowIfGreaterThan(
            minWordSizePt, maxWordSizePt, nameof(minWordSizePt));
    
        var statistics = wordStatistics.ToList();
    
        if (statistics.Count == 0)
            return [];
    
        var maxFrequency = statistics.Max(x => x.Value);
        var minFrequency = statistics.Min(x => x.Value);
    
        return statistics
            .Select(x => new SizedWord(
                x.Key,
                CalculateWordSize(
                    x.Value,
                    minFrequency,
                    maxFrequency,
                    minWordSizePt,
                    maxWordSizePt)))
            .ToList();
    }

    private static int CalculateWordSize(
        int frequency,
        int minFrequency,
        int maxFrequency,
        int minWordSizePt,
        int maxWordSizePt)
    {
        if (maxFrequency == minFrequency)
            return maxWordSizePt;
        
        var ratio = (double)(frequency - minFrequency) /
                    (maxFrequency - minFrequency);

        return minWordSizePt +
               (int)Math.Round(ratio * (maxWordSizePt - minWordSizePt));
    }
}