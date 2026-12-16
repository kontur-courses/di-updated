using System.Drawing;

namespace TagsCloudVisualization.Visualisation.Abstraction
{
    public interface IColoringStrategy
    {
        Color GetColor(string word, int frequency, int maxFrequency);
    }

}