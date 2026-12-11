using FluentAssertions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using TagsCloud.Rendering;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Tests.Rendering;

public class CloudRendererTests
{
    private static Image<Rgba32> RenderTwoTags()
    {
        var renderer = new CloudRenderer(new ImageSettings(10, Color.White),
            new TagSettings("Arial", 20, 20, 0), new SingleColorScheme(Color.Black));
        Tag[] tags =
        [
            new("кот", new Rectangle(-80, -30, 70, 40), 20, Point.Empty),
            new("пёс", new Rectangle(20, 20, 70, 40), 20, Point.Empty)
        ];

        return renderer.Render(tags);
    }

    [Test]
    public void Render_AddsPaddingAroundCloud()
    {
        using var image = RenderTwoTags();
        image.Size.Should().Be(new Size(190, 110));
    }

    [Test]
    public void Render_DrawsOnlyInsideTagBounds()
    {
        using var image = RenderTwoTags();
        using var firstTag = image.Clone(
            ctx => ctx.Crop(new Rectangle(10, 10, 70, 40)));
        using var secondTag = image.Clone(
            ctx => ctx.Crop(new Rectangle(110, 60, 70, 40)));

        var firstInk = CountInkPixels(firstTag);
        var secondInk = CountInkPixels(secondTag);
        firstInk.Should().BePositive();
        secondInk.Should().BePositive();
        CountInkPixels(image).Should().Be(firstInk + secondInk);
    }

    private static int CountInkPixels(Image<Rgba32> image)
    {
        var pixels = new Rgba32[image.Width * image.Height];
        image.CopyPixelDataTo(pixels);
        return pixels.Count(pixel => pixel != Color.White.ToPixel<Rgba32>());
    }
}
