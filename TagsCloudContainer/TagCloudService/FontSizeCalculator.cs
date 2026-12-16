using TagsCloudContainer.TagCloudService.Abstractions;
using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudService;

public class FontSizeCalculator : IFontSizeCalculator
{
    public FontSizedWord[] CalculateWordsFonts(Dictionary<string, int> wordsDictionary, int minFontSize, int maxFontSize)
    {
        int CalculateWordFont(int currentWordCount, int minWordCount, int maxWordCount)
        {
            if (maxWordCount == minWordCount)
                return (minFontSize + maxFontSize) / 2;
            var currentWordSizePiece = (double)(currentWordCount - minWordCount) / (Math.Max(1, maxWordCount - minWordCount));
            return (int)Math.Round(minFontSize + (maxFontSize - minFontSize) * currentWordSizePiece);
        }

        if (wordsDictionary.Count == 0)
            return Array.Empty<FontSizedWord>();

        var fontSizedWords = new FontSizedWord[wordsDictionary.Count];
        var minWordCount = wordsDictionary.Values.Min();
        var maxWordCount = wordsDictionary.Values.Max();
        var words = wordsDictionary.ToArray();
        for (var i = 0; i < words.Length; i++)
        {
            var word = words[i];
            fontSizedWords[i] = new FontSizedWord(word.Key, CalculateWordFont(word.Value, minWordCount, maxWordCount));
        }
        return fontSizedWords;
    }
}
