using SixLabors.ImageSharp;

namespace TagsCloud.Core.PlacementPointSource;

public interface IPlacementPointSource
{
    IEnumerable<Point> GetPoints();
}