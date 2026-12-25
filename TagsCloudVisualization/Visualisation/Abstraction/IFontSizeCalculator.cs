namespace TagsCloudVisualization.Visualisation.Abstraction
{
    public interface IFontSizeCalculator
    {
        float Calculate(int frequency, int maxFrequency);
    }
}
