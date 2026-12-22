using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using WordCloudGenerator.Building;
using WordCloudGenerator.Rendering.Interfaces;
using WordCloudGenerator.Words;


namespace WordCloudGenerator.Rendering
{
    internal class WordCloudRenderer : IWordCloudRenderer
    {
        private readonly IColorScheme colorScheme;
        private readonly IImageEncoderResolver encoderResolver;

        public WordCloudRenderer(IColorScheme colorScheme, IImageEncoderResolver encoderResolver)
        {
            this.colorScheme = colorScheme ?? throw new ArgumentNullException(nameof(colorScheme));
            this.encoderResolver = encoderResolver;
        }

        public void Render(
            IReadOnlyList<WordLayout> layouts,
            WordCloudRenderSettings settings,
            string outputPath)
        {
            if (layouts is null)
                throw new ArgumentNullException();
            if (settings is null)
                throw new ArgumentNullException();
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("OutputPath must be non-empty");
            if (layouts.Count == 0)
                throw new ArgumentException("Cannot render an empty layout");

            var minX = layouts.Min(l => l.Rectangle.Left);
            var minY = layouts.Min(l => l.Rectangle.Top);
            var maxX = layouts.Max(l => l.Rectangle.Right);
            var maxY = layouts.Max(l => l.Rectangle.Bottom);

            var imageWidth = settings.ImageWidth
                ?? (int)MathF.Ceiling(maxX - minX) + 2 * settings.Padding;
            var imageHeight = settings.ImageHeight
                ?? (int)MathF.Ceiling(maxY - minY) + 2 * settings.Padding;

            if (imageWidth <= 0 || imageHeight <= 0)
                throw new ArgumentException("Computed image size must be positive");

            var maxFrequency = layouts.Max(l => l.Frequency);
            var random = new Random(settings.ColorSeed);
            var fontFamily = ResolveFontFamily(settings.Font.Family);

            using var image = new Image<Rgba32>(imageWidth, imageHeight);

            image.Mutate(ctx => ctx.Paint(canvas =>
            {
                canvas.Clear(Brushes.Solid(settings.BackgroundColor));

                foreach (var layout in layouts)
                {
                    var rect = layout.Rectangle;
                    var x = rect.X - minX + settings.Padding;
                    var y = rect.Y - minY + settings.Padding;

                    var color = colorScheme.GetColor(
                        new Word(layout.Word, layout.Frequency), maxFrequency, random);

                    var imgRect = new Rectangle(
                        (int)MathF.Round(x),
                        (int)MathF.Round(y),
                        (int)MathF.Round(rect.Width),
                        (int)MathF.Round(rect.Height));

                    canvas.Fill(Brushes.Solid(color), imgRect);

                    var font = fontFamily.CreateFont(layout.FontSize);
                    var textBounds = TextMeasurer.Measure(layout.Word, new TextOptions(font));
                    var textMeasuredWidth = textBounds.Bounds.Width;
                    var textMeasuredHeight = textBounds.Bounds.Height;

                    var textOptions = new RichTextOptions(font)
                    {
                        Origin = new PointF(
                            x + (rect.Width - textMeasuredWidth) / 2,
                            y + (rect.Height - textMeasuredHeight) / 2),
                    };
                    canvas.DrawText(
                        textOptions,
                        layout.Word,
                        Brushes.Solid(settings.Font.DefaultColor),
                        null);
                }
            }));

            var directory = System.IO.Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            encoderResolver.Resolve(outputPath).Save(image, outputPath);
        }

        private static FontFamily ResolveFontFamily(string familyName)
        {
            if (!string.IsNullOrWhiteSpace(familyName)
                && SystemFonts.TryGet(familyName, out var family))
                return family;

            return SystemFonts.Families.First();
        }
    }
}