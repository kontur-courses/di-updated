using System.Drawing;
using System.Runtime.Versioning;
using TagsCloudContainer.TagCloudService.Abstractions;
using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudService;

public class WordSizeCalculator : IWordSizeCalculator
{
    private static readonly StringFormat TypographicFormat = (StringFormat)StringFormat.GenericTypographic.Clone();

    [SupportedOSPlatform("windows")]
    public SizedWord[] CalculateWordsSizes(FontSizedWord[] fontSizedWords, string fontFamily)
    {
        var sizedWords = new SizedWord[fontSizedWords.Length];
        using var bitmap = new Bitmap(1, 1);
        using var graphics = Graphics.FromImage(bitmap);
        var fonts = new Dictionary<(string, float), Font>();
        for (var i = 0; i < fontSizedWords.Length; i++)
        {
            var word = fontSizedWords[i];
            if (!fonts.TryGetValue((fontFamily, word.FontSize), out var font))
            {
                font = new Font(fontFamily, word.FontSize, GraphicsUnit.Pixel);
                fonts[(fontFamily, word.FontSize)] = font;
            }

            var wordSize = graphics.MeasureString(word.Word, font, PointF.Empty, TypographicFormat);
            sizedWords[i] = new SizedWord(word.Word, new Size((int)Math.Ceiling(wordSize.Width), (int)Math.Ceiling(wordSize.Height)), word.FontSize);
        }
        return sizedWords;
    }
}
