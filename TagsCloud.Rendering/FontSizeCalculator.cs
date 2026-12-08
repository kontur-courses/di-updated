namespace TagsCloud.Rendering;

public class FontSizeCalculator(FontSettings font)
{
    public int Calculate(int count, int minCount, int maxCount)
    {
        var range = Math.Max(1, maxCount - minCount);
        var ratio = (double)(count - minCount) / range;

        return font.MinSize + (int)Math.Round((font.MaxSize - font.MinSize) * ratio);
    }
}