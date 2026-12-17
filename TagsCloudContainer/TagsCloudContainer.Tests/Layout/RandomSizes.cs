using System.Drawing;

namespace TagsCloudContainer.Tests.Layout;

public static class RandomSizes
{
    public static IReadOnlyList<Size> Generate(int count, Size minSize, Size maxSize, int seed)
    {
        var random = new Random(seed);
        return Enumerable
            .Range(0, count)
            .Select(_ => new Size(
                random.Next(minSize.Width, maxSize.Width + 1),
                random.Next(minSize.Height, maxSize.Height + 1)))
            .ToList();
    }
}
