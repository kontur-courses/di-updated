using System.Drawing;

namespace TagCloud;

public interface ISpiral
{
    Point Center { get; }
    IEnumerable<Point> GetPointsOnSpiral();
}