using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public interface IBitmapCloudRenderer
{
    Bitmap Render(CloudLayout layout, CloudGenerationSettings settings);
}
