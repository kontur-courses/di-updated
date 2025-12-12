using System.Drawing;

namespace TagCloudContainer;

public interface ICloudVisualizer
{
    public void Render(List<Rectangle> rectangles, object tags, TagCloudSettings settings); 
}