using TagsCloudContainer.Abstractions;
using TagsCloudContainer.Models;

namespace TagsCloudContainer;

public class WordPlacer : IWordPlacer
{
    private readonly ICircularCloudLayouterFactory _circularCloudLayouterFactory;

    public WordPlacer(ICircularCloudLayouterFactory circularCloudLayouterFactory)
    {
        _circularCloudLayouterFactory = circularCloudLayouterFactory;
    }

    public RectangledWord[] PlaceWords(SizedWord[] words, int imageWidth, int imageHeight, double spiralStep, double radiusOffset, int indent)
    {
        var rectangledWords = new RectangledWord[words.Length];
        var circularCloudLayouter = _circularCloudLayouterFactory.CreateNewLayouter(imageWidth, imageHeight, spiralStep, radiusOffset, indent);

        for (var i = 0; i < words.Length; i++)
        {
            var word = words[i];
            var wordRectangle = circularCloudLayouter.PutNextRectangle(word.Size);
            rectangledWords[i] = new RectangledWord(word.Word, wordRectangle, word.FontSize);
        }
        return rectangledWords;
    }
}
