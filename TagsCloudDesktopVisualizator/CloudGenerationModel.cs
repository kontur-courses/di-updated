using TagsCloudContainer.Abstractions;
using TagsCloudContainer.Models;
using TagsCloudDesktopVisualizator.Abstractions;

namespace TagsCloudDesktopVisualizator;

public class CloudGenerationService : ICloudGenerationService
{
    private readonly IFileReader _fileReader;
    private readonly IFileParser _fileParser;
    private readonly IWordsHandler _wordsHandler;
    private readonly IFontSizeCalculator _fontSizeCalculator;
    private readonly IWordSizeCalculator _wordSizeCalculator;
    private readonly IWordPlacer _wordPlacer;
    private readonly ITagCloudSaver _tagCloudSaver;

    public CloudGenerationService(IFileReader fileReader, IFileParser fileParser, IWordsHandler wordsHandler,
        IFontSizeCalculator fontSizeCalculator, IWordSizeCalculator wordSizeCalculator,
        IWordPlacer wordPlacer, ITagCloudSaver tagCloudSaver)
    {
        _fileReader = fileReader;
        _fileParser = fileParser;
        _wordsHandler = wordsHandler;
        _fontSizeCalculator = fontSizeCalculator;
        _wordSizeCalculator = wordSizeCalculator;
        _wordPlacer = wordPlacer;
        _tagCloudSaver = tagCloudSaver;
    }

    public Bitmap GenerateTagCloud(TagCloudSettings settings, string inputPath)
    {

        var file = _fileReader.ReadFile(inputPath);
        var words = _fileParser.ParseFileWithWords(file);
        var wordsDictionary = _wordsHandler.HandleWordsToDictionary(words);
        var fontSizedWords = _fontSizeCalculator.CalculateWordsFonts(wordsDictionary, settings.MinFontSize, settings.MaxFontSize);
        var sizedWords = _wordSizeCalculator.CalculateWordsSizes(fontSizedWords, settings.FontFamily);
        var rectangledWords = _wordPlacer.PlaceWords(sizedWords, settings.ImageWidth, settings.ImageHeight,
            settings.SpiralStep, settings.RadiusOffset, settings.Indent);
        var tagCloud = _tagCloudSaver.Render(rectangledWords, settings.FontFamily,
            settings.ImageWidth, settings.ImageHeight, settings.BackgroundColor, settings.TextColor);
        return tagCloud;
    }
}
