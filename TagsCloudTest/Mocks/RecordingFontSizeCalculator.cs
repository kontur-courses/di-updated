using TagsCloudVisualization.Visualisation.Abstraction;

namespace TagsCloudTest.Mocks
{
    internal sealed class RecordingFontSizeCalculator : IFontSizeCalculator
    {
        public List<(int Frequency, int MaxFrequency)> Calls { get; } = new();

        public float Calculate(int frequency, int maxFrequency)
        {
            Calls.Add((frequency, maxFrequency));
            return frequency;
        }
    }
}
