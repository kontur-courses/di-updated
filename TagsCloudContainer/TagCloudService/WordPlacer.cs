using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudService.Abstractions;

namespace TagsCloudContainer.TagCloudService;

public class WordPlacer : IWordPlacer
{
    private readonly ICircularCloudLayouterFactory _circularCloudLayouterFactory;

    public WordPlacer(ICircularCloudLayouterFactory circularCloudLayouterFactory)
    {
        _circularCloudLayouterFactory = circularCloudLayouterFactory;
    }

    public RectangledWord[] PlaceWords(SizedWord[] words, CircularCloudLayouterSettings circularCloudLayouterSettings)
    {
        var rectangledWords = new RectangledWord[words.Length];
        var circularCloudLayouter = _circularCloudLayouterFactory.CreateNewLayouter(circularCloudLayouterSettings);

        for (var i = 0; i < words.Length; i++)
        {
            var word = words[i];
            var wordRectangle = circularCloudLayouter.PutNextRectangle(word.Size);
            rectangledWords[i] = new RectangledWord(word.Word, wordRectangle, word.FontSize);
        }
        return rectangledWords;
    }
}
