using System.Drawing;
using System.Drawing.Imaging;
using Autofac;
using FluentAssertions;
using TagsCloud.Cli;
using TagsCloud.Core;
using TagsCloud.Core.DependencyInjection;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;

namespace TagsCloud.Tests;

[TestFixture]
public class TagsCloudIntegrationTests
{
    private string tempDir;

    [SetUp]
    public void SetUp()
    {
        tempDir = Path.Combine(Path.GetTempPath(), $"tagscloud-integration-{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(tempDir))
            Directory.Delete(tempDir, recursive: true);
    }

    [Test]
    public void Container_ShouldResolvePipelineAndGenerateValidPngFromTextFile()
    {
        var inputPath = CreateSampleWordsFile("words.txt");
        using var container = BuildContainer();

        var analyzer = container.Resolve<ITextAnalyzer>();
        var generator = container.Resolve<ICloudGenerator>();

        var frequencies = analyzer.Analyze(new TextAnalysisSettings(inputPath));
        var pngBytes = generator.Generate(frequencies, new CloudGenerationSettings
        {
            ImageSize = new Size(600, 400),
            BackgroundColor = Color.White,
            ForegroundColor = Color.DarkBlue
        });

        frequencies.Select(f => f.Word).Should().NotContain(["и", "the", "на"]);
        using var bitmap = DecodeBitmap(pngBytes);
        bitmap.RawFormat.Should().Be(ImageFormat.Png);
        bitmap.Size.Should().Be(new Size(600, 400));
        HasDrawnForegroundPixels(bitmap, Color.White).Should().BeTrue();
    }

    [Test]
    public void Container_ShouldGenerateMultipleDifferentCloudsFromSingleText()
    {
        var inputPath = CreateSampleWordsFile("multi.txt");
        using var container = BuildContainer();

        var analyzer = container.Resolve<ITextAnalyzer>();
        var generator = container.Resolve<ICloudGenerator>();

        var frequencies = analyzer.Analyze(new TextAnalysisSettings(inputPath));

        var firstCloud = generator.Generate(frequencies, new CloudGenerationSettings
        {
            ImageSize = new Size(320, 240),
            ForegroundColor = Color.Navy,
            AlgorithmParameters = new Dictionary<string, string>
            {
                [CircularLayouterFactory.RadiusStepParameter] = "0.4",
                [CircularLayouterFactory.AngleStepParameter] = "0.05"
            }
        });

        var secondCloud = generator.Generate(frequencies, new CloudGenerationSettings
        {
            ImageSize = new Size(500, 350),
            ForegroundColor = Color.DarkRed,
            AlgorithmParameters = new Dictionary<string, string>
            {
                [CircularLayouterFactory.RadiusStepParameter] = "1.2",
                [CircularLayouterFactory.AngleStepParameter] = "0.2"
            }
        });

        using var firstBitmap = DecodeBitmap(firstCloud);
        using var secondBitmap = DecodeBitmap(secondCloud);

        firstBitmap.RawFormat.Should().Be(ImageFormat.Png);
        secondBitmap.RawFormat.Should().Be(ImageFormat.Png);
        firstBitmap.Size.Should().Be(new Size(320, 240));
        secondBitmap.Size.Should().Be(new Size(500, 350));
        secondCloud.Should().NotEqual(firstCloud);
    }

    [Test]
    public void CliMain_ShouldGeneratePngFile_WhenArgumentsAreValid()
    {
        var inputPath = CreateSampleWordsFile("cli-input.txt");
        var outputPath = Path.Combine(tempDir, "nested", "cloud.png");

        var exitCode = Program.Main([
            "--input", inputPath,
            "--output", outputPath,
            "--width", "400",
            "--height", "300",
            "--fg-color", "#1E3A8A",
            "--bg-color", "#F8FAFC"
        ]);

        exitCode.Should().Be(0);
        File.Exists(outputPath).Should().BeTrue();

        using var image = Image.FromFile(outputPath);
        image.RawFormat.Should().Be(ImageFormat.Png);
        image.Size.Should().Be(new Size(400, 300));
    }

    [Test]
    public void CliMain_ShouldReturnNonZeroExitCode_WhenInputFileIsMissing()
    {
        var missingPath = Path.Combine(tempDir, "missing.txt");
        var outputPath = Path.Combine(tempDir, "cloud.png");

        var exitCode = Program.Main(["--input", missingPath, "--output", outputPath]);

        exitCode.Should().Be(1);
        File.Exists(outputPath).Should().BeFalse();
    }

    [Test]
    public void CliMain_ShouldReturnNonZeroExitCode_WhenColorIsInvalid()
    {
        var inputPath = CreateSampleWordsFile("cli-invalid-color.txt");
        var outputPath = Path.Combine(tempDir, "cloud.png");

        var exitCode = Program.Main([
            "--input", inputPath,
            "--output", outputPath,
            "--fg-color", "NotARealColor123"
        ]);

        exitCode.Should().Be(1);
        File.Exists(outputPath).Should().BeFalse();
    }

    private string CreateSampleWordsFile(string fileName)
    {
        var path = Path.Combine(tempDir, fileName);
        File.WriteAllLines(path,
        [
            "Architecture",
            "architecture",
            "и",
            "Dependency",
            "dependency",
            "dependency",
            "the",
            "Injection",
            "на",
            "Container",
            "TagsCloud"
        ]);
        return path;
    }

    private static IContainer BuildContainer()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<TagsCloudModule>();
        return builder.Build();
    }

    private static Bitmap DecodeBitmap(byte[] bytes)
    {
        using var stream = new MemoryStream(bytes);
        return new Bitmap(stream);
    }

    private static bool HasDrawnForegroundPixels(Bitmap bitmap, Color background)
    {
        var bgArgb = background.ToArgb();
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (bitmap.GetPixel(x, y).ToArgb() != bgArgb)
                    return true;
            }
        }

        return false;
    }
}
