using System.Drawing;
using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudSavingService.Abstractions;

public interface ITagCloudSaver
{
    public Bitmap Render(RectangledWord[] tagCloud, TagCloudSaverSettings settings);
    public void Save(RectangledWord[] tagCloud, TagCloudSaverSettings settings);
}
