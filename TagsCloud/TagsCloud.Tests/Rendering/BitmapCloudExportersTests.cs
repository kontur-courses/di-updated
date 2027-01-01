using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.Rendering.Colorers;
using TagsCloud.Core.Rendering.Exporters;

namespace TagsCloud.Tests.Rendering;

[TestFixture]
public class BitmapCloudExportersTests
{
    [TestCaseSource(nameof(GetExporterCases))]
    public void Export_ShouldProduceValidRenderedImageInExpectedFormat(
        Func<IBitmapCloudRenderer, ICloudExporter> createExporter,
        ImageFormat expectedFormat,
        string[] expectedExtensions)
    {
        var renderer = new BitmapCloudRenderer([new SingleColorWordColorer()]);
        var exporter = createExporter(renderer);
        var bounds = new Rectangle(-50, -20, 100, 40);
        var layout = new CloudLayout([new PlacedWord("tags", 3, 28f, bounds)], bounds);
        var settings = new CloudGenerationSettings
        {
            ImageSize = new Size(320, 240),
            BackgroundColor = Color.White,
            ForegroundColor = Color.DarkBlue
        };

        var bytes = exporter.Export(layout, settings);

        exporter.SupportedExtensions.Should().BeEquivalentTo(expectedExtensions);
        bytes.Should().NotBeEmpty();

        using var stream = new MemoryStream(bytes);
        using var bitmap = new Bitmap(stream);
        bitmap.RawFormat.Should().Be(expectedFormat);
        bitmap.Size.Should().Be(new Size(320, 240));
        HasVisibleForegroundPixels(bitmap).Should().BeTrue();
    }

    private static bool HasVisibleForegroundPixels(Bitmap bitmap)
    {
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel.R < 220 || pixel.G < 220 || pixel.B < 220)
                    return true;
            }
        }

        return false;
    }

    private static IEnumerable<TestCaseData> GetExporterCases()
    {
        yield return new TestCaseData(
            (Func<IBitmapCloudRenderer, ICloudExporter>)(r => new JpegCloudExporter(r)),
            ImageFormat.Jpeg,
            new[] { ".jpg", ".jpeg" }).SetName("JpegCloudExporter");

        yield return new TestCaseData(
            (Func<IBitmapCloudRenderer, ICloudExporter>)(r => new BmpCloudExporter(r)),
            ImageFormat.Bmp,
            new[] { ".bmp" }).SetName("BmpCloudExporter");
    }
}
