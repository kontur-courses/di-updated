using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure;

/// <summary>
/// Возвращает топ слов по частоте в тексте
/// </summary>
public class WordStatisticsProvider : IWordStatisticsProvider
{
    /// <summary>
    /// Подсчитывает частоту встречаемости каждого слова
    /// </summary>
    public IReadOnlyDictionary<string, int> GetWordFrequencies(IEnumerable<string> words)
    {
        return words
            .GroupBy(word => word)
            .ToDictionary(group => group.Key, group => group.Count());
    }

    /// <summary>
    /// Возвращает заданное количество наиболее частотных слов
    /// При равной частоте слова сортируются по алфавиту
    /// </summary> 
    public IReadOnlyList<KeyValuePair<string, int>> GetTopWords(
        IEnumerable<string> words, int count)
    {
        return GetWordFrequencies(words)
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key)
            .Take(count)
            .ToList();
    }
}