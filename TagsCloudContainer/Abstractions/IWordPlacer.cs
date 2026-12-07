using TagsCloudContainer.Models;

namespace TagsCloudContainer.Abstractions;

public interface IWordPlacer
{
    public RectangledWord[] PlaceWords(SizedWord[] words, int imageWidth, int imageHeight, double spiralStep, double radiusOffset, int indent);
}
