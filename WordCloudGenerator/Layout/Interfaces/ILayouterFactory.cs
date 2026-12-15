using SixLabors.ImageSharp;
using TagsCloudVisualization.Layout;

namespace WordCloudGenerator.Layout.Interfaces
{
    public interface ILayouterFactory
    {
        ILayouter Create(PointF center);
    }
}