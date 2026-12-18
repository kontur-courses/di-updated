using System.Drawing;

namespace FractalPainting.Abstractions;

public interface ICenterPointProvider
{
    public Point GetNextCenterPosition();
}