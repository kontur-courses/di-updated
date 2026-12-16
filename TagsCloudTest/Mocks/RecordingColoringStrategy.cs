using System.Drawing;
using TagsCloudVisualization.Visualisation.Abstraction;

namespace TagsCloudTest.Mocks
{

    internal sealed class RecordingColoringStrategy : IColoringStrategy
    {
        public List<(string Word, int Frequency, int MaxFrequency)> Calls { get; } = new();

        public Color GetColor(string word, int frequency, int maxFrequency)
        {
            Calls.Add((word, frequency, maxFrequency));
            return Color.Black;
        }
    }
}
