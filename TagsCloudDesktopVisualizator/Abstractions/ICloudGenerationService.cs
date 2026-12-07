using TagsCloudContainer.Models;

namespace TagsCloudDesktopVisualizator.Abstractions;

public interface ICloudGenerationService
{
    public Bitmap GenerateTagCloud(TagCloudSettings settings, string inputPath);
}
