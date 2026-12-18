using System.Drawing;
using AwesomeAssertions;
using FractalPainting.Abstractions;
using FractalPainting.Domain;
using FractalPainting.Domain.Layout;
using FractalPainting.Infrastructure;

namespace di.Tests;

public class WordCloudRendererTests
{
    private sealed class FixedLayouterFactory : ICloudLayouterFactory
    {
        public Point Center { get; private set; }

        public ICloudLayouter Create(CloudLayouterType type, Point center)
        {
            Center = center;
            return new FixedLayouter();
        }
    }
    
    private readonly WordCloudDrawingConfig config = new(
        12, 36, new Size(200, 100), Color.Navy, Color.LightYellow, "Arial", 4);

    [Test]
    public void CreateTagCloudBitmap_UsesConfiguredImageSizeAndCenter()
    {
        var factory = new FixedLayouterFactory();
        var renderer = new WordCloudRenderer(factory);
        
        using var bitmap = renderer.CreateTagCloudBitmap([new SizedWord("кот", 24)], config);

        bitmap.Size.Should().Be(config.ImageSize);
        factory.Center.Should().Be(new Point(100, 50));
    }

    [Test]
    public void CreateTagCloudBitmap_EmptyCloudContainsOnlyBackgroundColor()
    {
        var renderer = new WordCloudRenderer(new FixedLayouterFactory());

        using var bitmap = renderer.CreateTagCloudBitmap([], config);

        PixelColors(bitmap).Should().OnlyContain(color => color == config.BackgroundColor.ToArgb());
    }

    [Test]
    public void CreateTagCloudBitmap_DrawsWordInConfiguredColor()
    {
        var renderer = new WordCloudRenderer(new FixedLayouterFactory());

        using var bitmap = renderer.CreateTagCloudBitmap([new SizedWord("облако", 28)], config);

        PixelColors(bitmap).Should().Contain(config.RectangleColor.ToArgb());
    }

    private static IEnumerable<int> PixelColors(Bitmap bitmap)
    {
        for (var y = 0; y < bitmap.Height; y++)
        for (var x = 0; x < bitmap.Width; x++)
            yield return bitmap.GetPixel(x, y).ToArgb();
    }

    private sealed class FixedLayouter : ICloudLayouter
    {
        public Rectangle PutNextRectangle(Size rectangleSize) => new(new Point(10, 10), rectangleSize);
    }
}


