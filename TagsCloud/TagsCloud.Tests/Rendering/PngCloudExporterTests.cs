using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.Rendering.Colorers;
using TagsCloud.Core.Rendering.Exporters;

namespace TagsCloud.Tests.Rendering;

[TestFixture]
public class PngCloudExporterTests
{
    [Test]
    public void SupportedExtensions_ShouldContainPng()
    {
        var exporter = new PngCloudExporter(new BitmapCloudRenderer([new SingleColorWordColorer()]));

        exporter.SupportedExtensions.Should().ContainSingle().Which.Should().Be(".png");
    }

    [Test]
    public void Export_ShouldProduceValidPngBytesWithConfiguredDimensions()
    {
        var exporter = new PngCloudExporter(new BitmapCloudRenderer([new SingleColorWordColorer()]));
        var bounds = new Rectangle(-50, -20, 100, 40);
        var layout = new CloudLayout([new PlacedWord("tags", 3, 28f, bounds)], bounds);
        var settings = new CloudGenerationSettings { ImageSize = new Size(320, 240) };

        var bytes = exporter.Export(layout, settings);

        bytes.Should().NotBeEmpty();
        using var stream = new MemoryStream(bytes);
        using var image = Image.FromStream(stream);
        image.RawFormat.Should().Be(ImageFormat.Png);
        image.Size.Should().Be(new Size(320, 240));
    }

    [Test]
    public void Export_ShouldUseInjectedRendererInterface()
    {
        using var expectedBitmap = new Bitmap(16, 12);
        var exporter = new PngCloudExporter(new StubBitmapRenderer(expectedBitmap));

        var bytes = exporter.Export(new CloudLayout([], Rectangle.Empty), new CloudGenerationSettings());

        using var image = Image.FromStream(new MemoryStream(bytes));
        image.RawFormat.Should().Be(ImageFormat.Png);
        image.Size.Should().Be(new Size(16, 12));
    }

    private class StubBitmapRenderer(Bitmap bitmap) : IBitmapCloudRenderer
    {
        public Bitmap Render(CloudLayout layout, CloudGenerationSettings settings) => new(bitmap);
    }
}
