using System.Drawing;
using TagsCloudVisualization.Visualisation.Abstraction;


namespace TagsCloudVisualization.Visualisation
{
    public class GdiTextMeasurer : ITextMeasurer
    {
        private readonly string fontFamily;

        public GdiTextMeasurer(AppSettings settings) => fontFamily = settings.FontFamily;

        public Size Measure(string text, float fontSize)
        {
            using var bitmap = new Bitmap(1, 1);
            using var graphics = Graphics.FromImage(bitmap);
            using var font = new Font(fontFamily, fontSize);

            var size = graphics.MeasureString(text, font);
            return new Size((int)Math.Ceiling(size.Width), (int)Math.Ceiling(size.Height));
        }

    }
}
