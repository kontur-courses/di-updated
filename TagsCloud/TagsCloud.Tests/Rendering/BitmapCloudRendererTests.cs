using System.Drawing;
using FluentAssertions;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.Rendering.Colorers;

namespace TagsCloud.Tests.Rendering;

[TestFixture]
public class BitmapCloudRendererTests
{
    [Test]
    public void SingleColorWordColorer_ShouldReturnConfiguredForegroundColor()
    {
        var colorer = new SingleColorWordColorer();
        var settings = new CloudGenerationSettings { ForegroundColor = Color.Crimson };
        var word = new PlacedWord("test", 1, 20f, new Rectangle(0, 0, 40, 20));

        var colors = colorer.GetColors(new CloudLayout([word], word.Bounds), settings);

        colorer.Name.Should().Be(SingleColorWordColorer.StrategyName);
        colors.Should().Equal(Color.Crimson);
    }

    [Test]
    public void Render_ShouldCreateBitmapFilledWithBackgroundColor_WhenLayoutIsEmpty()
    {
        var renderer = new BitmapCloudRenderer([new SingleColorWordColorer()]);
        var settings = new CloudGenerationSettings
        {
            ImageSize = new Size(120, 80),
            BackgroundColor = Color.Navy
        };

        using var bitmap = renderer.Render(new CloudLayout([], Rectangle.Empty), settings);

        bitmap.Size.Should().Be(new Size(120, 80));
        bitmap.GetPixel(0, 0).ToArgb().Should().Be(Color.Navy.ToArgb());
        bitmap.GetPixel(60, 40).ToArgb().Should().Be(Color.Navy.ToArgb());
        bitmap.GetPixel(119, 79).ToArgb().Should().Be(Color.Navy.ToArgb());
    }

    [Test]
    public void Render_ShouldDrawWordsUsingForegroundColor()
    {
        var renderer = new BitmapCloudRenderer([new SingleColorWordColorer()]);
        var bounds = new Rectangle(-100, -30, 200, 60);
        var layout = new CloudLayout([new PlacedWord("CLOUD", 5, 42f, bounds)], bounds);
        var settings = new CloudGenerationSettings
        {
            ImageSize = new Size(300, 150),
            BackgroundColor = Color.White,
            ForegroundColor = Color.DarkBlue
        };

        using var bitmap = renderer.Render(layout, settings);

        CountNonBackgroundPixels(bitmap, Color.White).Should().BeGreaterThan(20);
    }

    [Test]
    public void Render_ShouldScaleDownOversizedLayoutToFitImageSize()
    {
        var renderer = new BitmapCloudRenderer([new SingleColorWordColorer()]);
        var bounds = new Rectangle(-600, -300, 1200, 600);
        var layout = new CloudLayout([new PlacedWord("BIGWORD", 10, 120f, bounds)], bounds);
        var settings = new CloudGenerationSettings
        {
            ImageSize = new Size(200, 100),
            BackgroundColor = Color.White,
            ForegroundColor = Color.Black
        };

        using var bitmap = renderer.Render(layout, settings);

        bitmap.Size.Should().Be(new Size(200, 100));
        CountNonBackgroundPixels(bitmap, Color.White).Should().BeGreaterThan(10);
    }

    [Test]
    public void Render_ShouldThrowNotSupportedException_WhenColoringStrategyIsUnknown()
    {
        var renderer = new BitmapCloudRenderer([new SingleColorWordColorer()]);
        var settings = new CloudGenerationSettings { ColoringStrategy = "unknown" };

        var action = () => renderer.Render(new CloudLayout([], Rectangle.Empty), settings);

        action.Should().Throw<NotSupportedException>();
    }

    [TestCase(0, 100)]
    [TestCase(100, 0)]
    [TestCase(-10, 100)]
    public void Render_ShouldThrowArgumentOutOfRangeException_WhenImageSizeIsNotPositive(int width, int height)
    {
        var renderer = new BitmapCloudRenderer([new SingleColorWordColorer()]);
        var settings = new CloudGenerationSettings { ImageSize = new Size(width, height) };

        var action = () => renderer.Render(new CloudLayout([], Rectangle.Empty), settings);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    private static int CountNonBackgroundPixels(Bitmap bitmap, Color background)
    {
        var bgArgb = background.ToArgb();
        var count = 0;

        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (bitmap.GetPixel(x, y).ToArgb() != bgArgb)
                    count++;
            }
        }

        return count;
    }
}
