using System.Drawing;
using System.Drawing.Imaging;
using FractalPainting.Abstractions;
using FractalPainting.Infrastructure;

namespace FractalPainting.Domain.Layout;

public class WordTagCloudRenderer(
    IFileReader fileReader,
    IWordStatisticsProvider wordStatisticsProvider,
    FileTextProcessor fileTextProcessor
)
{
    private const int MaxWordSizePt = 200;
    private const int MinWordSizePt = 50;
    
    public void Draw(
        string outputImagePath, 
        string inputWordsPath, 
        int minWordSizePt = MinWordSizePt, 
        int maxWordSizePt = MaxWordSizePt)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(MaxWordSizePt, 0, nameof(MaxWordSizePt));
        
        var lines = fileReader.ReadLines(inputWordsPath);
        var processedWords = fileTextProcessor.Process(lines);
        var topWords = wordStatisticsProvider.GetTopWords(processedWords, processedWords.Length);
        var wordsWithSizes = GetWordsWithSize(
            topWords, minWordSizePt, maxWordSizePt);

        RenderToFile(outputImagePath, wordsWithSizes);
    }

    private List<(string word, int sizePt)> GetWordsWithSize(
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

        if (maxFrequency == minFrequency)
            return statistics.Select(x => (x.Key, maxWordSizePt)).ToList();

        return statistics.Select(x =>
        {
            var ratio = (double)(x.Value - minFrequency) /
                        (maxFrequency - minFrequency);

            var size = minWordSizePt +
                       (int)Math.Round(ratio * (maxWordSizePt - minWordSizePt));

            return (x.Key, size);
        }).ToList();
    }
    
    private void RenderToFile(
        string outputImagePath,
        List<(string word, int sizePt)> wordsWithSize)
    {
        const int imageWidth = 1600;
        const int imageHeight = 1000;
        const int padding = 30;
        const int spacing = 10;

        using var bitmap = new Bitmap(imageWidth, imageHeight);
        using var graphics = Graphics.FromImage(bitmap);
        using var brush = new SolidBrush(Color.Black);

        graphics.Clear(Color.White);
        graphics.TextRenderingHint =
            System.Drawing.Text.TextRenderingHint.AntiAlias;

        var x = padding;
        var y = padding;
        var lineHeight = 0;

        foreach (var (word, sizePt) in wordsWithSize)
        {
            using var font = new Font("Arial", sizePt, FontStyle.Bold);
            var textSize = graphics.MeasureString(word, font);

            if (x + textSize.Width > imageWidth - padding)
            {
                x = padding;
                y += lineHeight + spacing;
                lineHeight = 0;
            }

            if (y + textSize.Height > imageHeight - padding)
                break;

            graphics.DrawString(word, font, brush, x, y);

            x += (int)Math.Ceiling(textSize.Width) + spacing;
            lineHeight = Math.Max(
                lineHeight,
                (int)Math.Ceiling(textSize.Height));
        }

        var directory = Path.GetDirectoryName(outputImagePath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        bitmap.Save(outputImagePath, ImageFormat.Png);
    }
}