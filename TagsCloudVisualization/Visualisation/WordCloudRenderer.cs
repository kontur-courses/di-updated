using System.Drawing;
using TagsCloudVisualization.WordWorker.Model;
using TagsCloudVisualization.Visualisation.Abstraction;


namespace TagsCloudVisualization.Visualisation
{
    public sealed class WordCloudRenderer : IImageRenderer
    {
        private readonly AppSettings settings;

        public WordCloudRenderer(AppSettings settings) => this.settings = settings;

        public Image Render(IReadOnlyList<PlacedWord> words, IColoringStrategy coloring)
        {
            var bitmap = new Bitmap(settings.ImageSize.Width, settings.ImageSize.Height);
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(settings.BackgroundColor);

            var maxFrequency = words.Select(w => w.Frequency).DefaultIfEmpty(1).Max();

            foreach (var word in words)
            {
                using var font = new Font(settings.FontFamily, word.FontSize);
                using var brush = new SolidBrush(coloring.GetColor(word.Text, word.Frequency, maxFrequency));
                graphics.DrawString(word.Text, font, brush, word.Rect.Location);
            }

            return bitmap;
        }
    }
}
