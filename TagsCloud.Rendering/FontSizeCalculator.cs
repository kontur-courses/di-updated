namespace TagsCloud.Rendering;

public class FontSizeCalculator(TagSettings tag)
{
    public int Calculate(int count, int minCount, int maxCount)
    {
        var range = Math.Max(1, maxCount - minCount);
        var ratio = (double)(count - minCount) / range;

        return tag.MinSize + (int)Math.Round((tag.MaxSize - tag.MinSize) * ratio);
    }
}