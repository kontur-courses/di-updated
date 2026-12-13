using System.Drawing;

namespace TagsCloudVisualization.WordWorker.Model
{
    public record PlacedWord(string Text, int Frequency, Rectangle Rect, float FontSize)
    {

    }
}
