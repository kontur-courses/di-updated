using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using TagsCloud.Core;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.Rendering.Colorers;
using TagsCloud.Core.Rendering.Exporters;

namespace TagsCloud.Tests;

[TestFixture]
public class CloudGeneratorTests
{
    private CloudGenerator generator;

    [SetUp]
    public void SetUp()
    {
        var measurer = new GraphicsTextMeasurer();
        var layoutBuilder = new CloudLayoutBuilder([new CircularLayouterFactory()], measurer);
        var renderer = new BitmapCloudRenderer([new SingleColorWordColorer()]);
        generator = new CloudGenerator(
            new LinearFontSizeCalculator(),
            layoutBuilder,
            [new PngCloudExporter(renderer)]);
    }

    [Test]
    public void Generate_ShouldProduceValidPngImage_FromWordFrequencies()
    {
        var words = new[]
        {
            new WordFrequency("architecture", 5),
            new WordFrequency("dependency", 3),
            new WordFrequency("injection", 2),
            new WordFrequency("cloud", 1)
        };
        var settings = new CloudGenerationSettings
        {
            ImageSize = new Size(500, 400),
            BackgroundColor = Color.White,
            ForegroundColor = Color.DarkSlateBlue
        };

        var bytes = generator.Generate(words, settings);

        using var stream = new MemoryStream(bytes);
        using var image = Image.FromStream(stream);
        image.RawFormat.Should().Be(ImageFormat.Png);
        image.Size.Should().Be(new Size(500, 400));
    }

    [TestCase("png")]
    [TestCase(".PNG")]
    public void Generate_ShouldAcceptOutputFormatWithOrWithoutLeadingDot(string outputFormat)
    {
        var words = new[] { new WordFrequency("hello", 2) };
        var settings = new CloudGenerationSettings
        {
            ImageSize = new Size(200, 150),
            OutputFormat = outputFormat
        };

        var bytes = generator.Generate(words, settings);

        using var stream = new MemoryStream(bytes);
        using var image = Image.FromStream(stream);
        image.RawFormat.Should().Be(ImageFormat.Png);
    }

    [Test]
    public void Generate_ShouldSupportMultipleCloudsFromSameWordsWithDifferentSettings()
    {
        var words = new[]
        {
            new WordFrequency("first", 4),
            new WordFrequency("second", 2),
            new WordFrequency("third", 1)
        };

        var firstBytes = generator.Generate(words, new CloudGenerationSettings
        {
            ImageSize = new Size(300, 200),
            ForegroundColor = Color.Black,
            AlgorithmParameters = new Dictionary<string, string>
            {
                [CircularLayouterFactory.AngleStepParameter] = "0.05"
            }
        });

        var secondBytes = generator.Generate(words, new CloudGenerationSettings
        {
            ImageSize = new Size(450, 350),
            ForegroundColor = Color.DarkRed,
            AlgorithmParameters = new Dictionary<string, string>
            {
                [CircularLayouterFactory.AngleStepParameter] = "0.2"
            }
        });

        using var firstImage = Image.FromStream(new MemoryStream(firstBytes));
        using var secondImage = Image.FromStream(new MemoryStream(secondBytes));

        firstImage.Size.Should().Be(new Size(300, 200));
        secondImage.Size.Should().Be(new Size(450, 350));
        secondBytes.Should().NotEqual(firstBytes);
    }

    [Test]
    public void Generate_ShouldSupportAdditionalImageFormats_WhenExportersRegistered()
    {
        var measurer = new GraphicsTextMeasurer();
        var layoutBuilder = new CloudLayoutBuilder([new CircularLayouterFactory()], measurer);
        var renderer = new BitmapCloudRenderer([new SingleColorWordColorer()]);
        var multiGenerator = new CloudGenerator(
            new LinearFontSizeCalculator(),
            layoutBuilder,
            [new PngCloudExporter(renderer), new JpegCloudExporter(renderer), new BmpCloudExporter(renderer)]);

        var words = new[]
        {
            new WordFrequency("architecture", 5),
            new WordFrequency("cloud", 2)
        };

        var jpgBytes = multiGenerator.Generate(words, new CloudGenerationSettings
        {
            ImageSize = new Size(300, 200),
            OutputFormat = ".jpg"
        });
        var bmpBytes = multiGenerator.Generate(words, new CloudGenerationSettings
        {
            ImageSize = new Size(300, 200),
            OutputFormat = "BMP"
        });

        using var jpgStream = new MemoryStream(jpgBytes);
        using var jpgImage = Image.FromStream(jpgStream);
        jpgImage.RawFormat.Should().Be(ImageFormat.Jpeg);
        jpgImage.Size.Should().Be(new Size(300, 200));

        using var bmpStream = new MemoryStream(bmpBytes);
        using var bmpImage = Image.FromStream(bmpStream);
        bmpImage.RawFormat.Should().Be(ImageFormat.Bmp);
        bmpImage.Size.Should().Be(new Size(300, 200));

        bmpBytes.Should().NotEqual(jpgBytes);
    }

    [Test]
    public void Generate_ShouldThrowNotSupportedException_WhenOutputFormatIsUnknown()
    {
        var settings = new CloudGenerationSettings { OutputFormat = ".svg" };

        var action = () => generator.Generate([], settings);

        action.Should().Throw<NotSupportedException>();
    }
}
