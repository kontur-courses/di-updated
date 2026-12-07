using System.Drawing;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer;

public class CircularCloudLayouterFactory : ICircularCloudLayouterFactory
{
    public ICircularCloudLayouter CreateNewLayouter(int imageWidth, int imageHeight, double spiralStep, double radiusOffset, int indent)
    {
        return new CircularCloudLayouter(new Point(imageWidth / 2, imageHeight / 2),
            spiralStep, radiusOffset, indent);
    }
}
