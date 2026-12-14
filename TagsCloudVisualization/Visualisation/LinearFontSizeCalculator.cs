using TagsCloudVisualization.Visualisation.Abstraction;

namespace TagsCloudVisualization.Visualisation
{
    public class LinearFontSizeCalculator : IFontSizeCalculator
    {
        private readonly float minSize;
        private readonly float maxSize;

        public LinearFontSizeCalculator(AppSettings settings)
        {
            minSize = settings.MinFontSize;
            maxSize = settings.MaxFontSize;
        }

        public float Calculate(int frequency, int maxFrequency) =>
            minSize + (maxSize - minSize) * frequency / maxFrequency;
    }
}
