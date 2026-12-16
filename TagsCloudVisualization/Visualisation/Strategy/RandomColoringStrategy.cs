using System.Drawing;
using TagsCloudVisualization.Visualisation.Abstraction;


namespace TagsCloudVisualization.Visualisation.Strategy
{
    public class RandomColoringStrategy : IColoringStrategy
    {
        private readonly IReadOnlyList<Color> palette;
        private readonly Random random;

        public RandomColoringStrategy(IReadOnlyList<Color> palette, Random random)
        {
            this.palette = palette;
            this.random = random;
        }

        public Color GetColor(string word, int frequency, int maxFrequency) =>
            palette[random.Next(palette.Count)];
    }
}
