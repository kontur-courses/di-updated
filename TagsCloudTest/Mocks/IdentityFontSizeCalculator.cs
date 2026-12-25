using TagsCloudVisualization.Visualisation.Abstraction;

namespace TagsCloudTest.Mocks
{
    internal sealed class IdentityFontSizeCalculator : IFontSizeCalculator
    {
        public float Calculate(int frequency, int maxFrequency) => frequency;
    }
}
