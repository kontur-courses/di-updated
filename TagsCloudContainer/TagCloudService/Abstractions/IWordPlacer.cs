using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudService.Abstractions;

public interface IWordPlacer
{
    public RectangledWord[] PlaceWords(SizedWord[] words, CircularCloudLayouterSettings circularCloudLayouterSettings);
}
