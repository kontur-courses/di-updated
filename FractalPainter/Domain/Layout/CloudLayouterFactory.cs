using System.Drawing;
using FractalPainting.Abstractions;

namespace FractalPainting.Domain.Layout;

public class CloudLayouterFactory : ICloudLayouterFactory
{
    public ICloudLayouter Create(CloudLayouterType type, Point center)
    {
        return type switch
        {
            CloudLayouterType.Circular => new CircularCloudLayouter(center),
            _ => throw new ArgumentException(nameof(type))
        };
    }
}