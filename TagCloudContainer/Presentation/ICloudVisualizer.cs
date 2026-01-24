using System.Drawing;

namespace TagCloudContainer;

public interface ICloudVisualizer
{
    public void Render(IEnumerable<Tag> tags, TagCloudSettings settings);
}