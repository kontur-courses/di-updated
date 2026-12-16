using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudService.Abstractions;

namespace TagsCloudContainer.TagCloudService;

public class TagCloudService : ITagCloudService
{
    private readonly IWordFrequencyCounter _wordFrequencyCounter;
    private readonly IFontSizeCalculator _fontSizeCalculator;
    private readonly IWordSizeCalculator _wordSizeCalculator;
    private readonly IWordPlacer _wordPlacer;

    public TagCloudService(IWordFrequencyCounter wordFrequencyCounter, IFontSizeCalculator fontSizeCalculator, IWordSizeCalculator wordSizeCalculator, IWordPlacer wordPlacer)
    {
        _wordFrequencyCounter = wordFrequencyCounter;
        _fontSizeCalculator = fontSizeCalculator;
        _wordSizeCalculator = wordSizeCalculator;
        _wordPlacer = wordPlacer;
    }
    public RectangledWord[] GetTagCloudWordRectangles(string[] words, TagCloudSettings settings)
    {
        var wordsDictionary = _wordFrequencyCounter.CountWordFrequencies(words);
        var fontSizedWords = _fontSizeCalculator.CalculateWordsFonts(wordsDictionary, settings.MinFontSize, settings.MaxFontSize);
        var sizedWords = _wordSizeCalculator.CalculateWordsSizes(fontSizedWords, settings.FontFamily);
        var rectangledWords = _wordPlacer.PlaceWords(sizedWords,
            new CircularCloudLayouterSettings
            {
                ImageWidth = settings.ImageWidth,
                ImageHeight = settings.ImageHeight,
                SpiralStep = settings.SpiralStep,
                RadiusOffset = settings.RadiusOffset,
                Indent = settings.Indent
            });
        return rectangledWords;
    }
}
