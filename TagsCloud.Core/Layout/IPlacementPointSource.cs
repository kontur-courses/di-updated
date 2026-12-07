using System.Drawing;

namespace TagsCloud.Core.Layout;

public interface IPlacementPointSource
{
    IEnumerable<Point> GetPoints();
}