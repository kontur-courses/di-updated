using TagsCloudVisualization.Layout.Interfaces;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Layout;

public class CircularLayout : ILayout
{
    public IReadOnlyList<PlacedWord> Arrange(
        IReadOnlyList<WordWithSize> words, LayoutOptions options)
    {
        var layouter = new CircularCloudLayouter(options.Center, options.Indent);
        var result = new List<PlacedWord>(words.Count);

        foreach (var word in words)
        {
            var rectangle = layouter.PutNextRectangle(word.PixelSize);
            result.Add(new PlacedWord(word.Text, word.FontSize, rectangle));
        }

        return result;
    }
}