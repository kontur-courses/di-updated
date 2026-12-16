using System.Drawing;
using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudSavingService.Abstractions;

public interface ITagCloudSavingService
{
    public void Save(RectangledWord[] tagCloud, TagCloudSaverSettings settings);
    public Bitmap Render(RectangledWord[] tagCloud, TagCloudSaverSettings settings);
}
