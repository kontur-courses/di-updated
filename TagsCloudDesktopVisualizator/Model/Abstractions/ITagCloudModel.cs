using TagsCloudContainer.Models;

namespace TagsCloudDesktopVisualizator.Model.Abstractions;

public interface ITagCloudModel
{
    public Bitmap GenerateTagCloud(TagCloudSettings settings, string inputPath);
}
