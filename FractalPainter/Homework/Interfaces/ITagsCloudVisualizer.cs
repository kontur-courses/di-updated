using System.Drawing;
using FractalPainting.Homework.Visualization;

namespace FractalPainting.Homework.Interfaces;

public interface ITagsCloudVisualizer
{
    Bitmap Visualize(IReadOnlyCollection<Rectangle> rectangles, Style style, Size imageSize);
    void Save(string path, Image image);
}
