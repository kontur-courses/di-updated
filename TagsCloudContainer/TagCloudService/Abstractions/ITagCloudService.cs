using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudService.Abstractions;

public interface ITagCloudService
{
    public RectangledWord[] GetTagCloudWordRectangles(string[] words, TagCloudSettings settings);
}
