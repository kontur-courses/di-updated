using System.Drawing;

namespace TagsCloud.Core.PlacementPointSource;

public interface IPlacementPointSource
{
    IEnumerable<Point> GetPoints();
}