using System.Drawing;
using TagsCloudContainer.TagCloudService.Abstractions;
using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudService;

public class CircularCloudLayouterFactory : ICircularCloudLayouterFactory
{
    public ICircularCloudLayouter CreateNewLayouter(CircularCloudLayouterSettings circularCloudLayouterSettings)
    {
        return new CircularCloudLayouter(new Point(circularCloudLayouterSettings.ImageWidth / 2, circularCloudLayouterSettings.ImageHeight / 2),
            circularCloudLayouterSettings.SpiralStep, circularCloudLayouterSettings.RadiusOffset, circularCloudLayouterSettings.Indent);
    }
}
