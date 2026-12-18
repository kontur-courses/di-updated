using SkiaSharp;
using System.Drawing;
using TagsCloudVisualization.Layout.Interfaces;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Layout;

public class WordSizeCalculator : ISizeCalculator
{
    public IReadOnlyList<WordWithSize> Calculate(
        IReadOnlyList<WordFrequency> words,
        string fontFamily,
        int minFontSize,
        int maxFontSize)
    {
        if (words.Count == 0)
            return Array.Empty<WordWithSize>();

        if (minFontSize <= 0 || maxFontSize < minFontSize)
            throw new ArgumentException(
                $"Invalid font size range: min={minFontSize}, max={maxFontSize}");

        var minCount = words.Min(w => w.Count);
        var maxCount = words.Max(w => w.Count);
        var countRange = maxCount - minCount;

        var result = new List<WordWithSize>(words.Count);
        foreach (var word in words)
        {
            var fontSize = countRange == 0
                ? maxFontSize
                : minFontSize + (int)Math.Round(
                    (maxFontSize - minFontSize) * (word.Count - minCount) / (double)countRange,
                    MidpointRounding.AwayFromZero);

            var pixelSize = Measure(word.Text, fontFamily, fontSize);
            result.Add(new WordWithSize(word.Text, fontSize, pixelSize));
        }

        result.Sort((a, b) => b.FontSize.CompareTo(a.FontSize));
        return result;
    }

    private static Size Measure(string text, string fontFamily, int fontSize)
    {
        using var typeface = SKTypeface.FromFamilyName(fontFamily);
        using var font = new SKFont(typeface, fontSize);

        var width = (int)Math.Ceiling(font.MeasureText(text));
        var metrics = font.Metrics;
        var height = (int)Math.Ceiling(-metrics.Ascent + metrics.Descent);

        return new Size(Math.Max(1, width), Math.Max(1, height));
    }
}