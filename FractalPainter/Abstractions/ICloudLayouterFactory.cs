using System.Drawing;

namespace FractalPainting.Abstractions;

public interface ICloudLayouterFactory
{
    ICloudLayouter Create(CloudLayouterType type, Point center);
}