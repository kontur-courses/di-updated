using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Layout.Interfaces;

public interface ILayout
{
    IReadOnlyList<PlacedWord> Arrange(
        IReadOnlyList<WordWithSize> words,
        LayoutOptions options);
}