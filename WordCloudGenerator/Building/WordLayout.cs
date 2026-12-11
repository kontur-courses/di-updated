using SixLabors.ImageSharp;

namespace WordCloudGenerator.Building
{
    public class WordLayout
    {
        public string Word { get; }
        public int Frequency { get; }
        public RectangleF Rectangle { get; }
        public float FontSize { get; }

        public WordLayout(string word, int frequency, RectangleF rectangle, float fontSize)
        {
            Word = word;
            Frequency = frequency;
            Rectangle = rectangle;
            FontSize = fontSize;
        }
    }
}