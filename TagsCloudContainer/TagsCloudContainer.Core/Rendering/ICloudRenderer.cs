using System.Drawing;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Rendering;

public interface ICloudRenderer
{
    Bitmap Render(IReadOnlyList<Tag> tags, string fontFamilyName, RenderSettings settings);
}
