using System.Drawing;
using TagsCloudVisualization.Visualisation.Abstraction;

namespace TagsCloudVisualization.Visualisation.Strategy
{
    public class MonochromColoringStrategy : IColoringStrategy
    {
        private readonly Color color;

        public MonochromColoringStrategy(Color color) => this.color = color;

        public Color GetColor(string word, int frequency, int maxFrequency) => color;
    }
}
