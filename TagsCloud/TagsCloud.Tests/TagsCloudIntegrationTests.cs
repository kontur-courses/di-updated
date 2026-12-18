using System.Drawing;
using System.Drawing.Imaging;
using System.IO.Compression;
using System.Text;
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

    [Test]
    public void Container_ShouldAnalyzeDocxAndHtmlAndExportToBmpAndJpeg()
    {
        var docxPath = CreateSampleDocxFile("sample.docx");
        var htmlPath = CreateSampleHtmlFile("sample.html");
        using var container = BuildContainer();

        var analyzer = container.Resolve<ITextAnalyzer>();
        var generator = container.Resolve<ICloudGenerator>();

        var docxWords = analyzer.Analyze(new TextAnalysisSettings(docxPath));
        var htmlWords = analyzer.Analyze(new TextAnalysisSettings(htmlPath));

        var bmpBytes = generator.Generate(docxWords, new CloudGenerationSettings
        {
            ImageSize = new Size(400, 300),
            OutputFormat = ".bmp",
            ColoringStrategy = "radial",
            ForegroundColor = Color.DarkRed,
            ColoringParameters = new Dictionary<string, string>
            {
                ["secondary-color"] = "#64748B"
            }
        });
        var singleBmpBytes = generator.Generate(docxWords, new CloudGenerationSettings
        {
            ImageSize = new Size(400, 300),
            OutputFormat = ".bmp",
            ColoringStrategy = "single",
            ForegroundColor = Color.DarkRed
        });
        var jpgBytes = generator.Generate(htmlWords, new CloudGenerationSettings
        {
            ImageSize = new Size(400, 300),
            OutputFormat = ".jpeg",
            BackgroundColor = Color.FromArgb(15, 23, 42),
            ColoringStrategy = "palette"
        });

        docxWords.Select(w => w.Word).Should().Contain(["architecture", "dependency"]);
        htmlWords.Select(w => w.Word).Should().Contain(["injection", "container", "pipeline", "cloud"]);
        htmlWords.Select(w => w.Word).Should().NotContain(["the", "ignoredscriptword"]);

        using var bmpImage = DecodeBitmap(bmpBytes);
        bmpImage.RawFormat.Should().Be(ImageFormat.Bmp);
        bmpImage.Size.Should().Be(new Size(400, 300));
        HasDrawnForegroundPixels(bmpImage, Color.White).Should().BeTrue();
        bmpBytes.Should().NotEqual(singleBmpBytes);

        using var jpgStream = new MemoryStream(jpgBytes);
        using var jpgImage = new Bitmap(jpgStream);
        jpgImage.RawFormat.Should().Be(ImageFormat.Jpeg);
        jpgImage.Size.Should().Be(new Size(400, 300));
        HasDrawnForegroundPixels(jpgImage, Color.FromArgb(15, 23, 42), tolerance: 25).Should().BeTrue();
    }

    [Test]
    public void CliMain_ShouldGeneratePngFromDocxWithGradientColoring()
    {
        var inputPath = CreateSampleDocxFile("notes.docx");
        var outputPath = Path.Combine(tempDir, "cloud.png");
        var singleOutputPath = Path.Combine(tempDir, "cloud-single.png");

        var exitCode = Program.Main([
            "--input", inputPath,
            "--output", outputPath,
            "--width", "500",
            "--height", "400",
            "--min-font", "24",
            "--max-font", "64",
            "--coloring", "frequency",
            "--fg-color", "#1E3A8A",
            "--secondary-color", "#94A3B8"
        ]);

        var singleExitCode = Program.Main([
            "--input", inputPath,
            "--output", singleOutputPath,
            "--width", "500",
            "--height", "400",
            "--min-font", "24",
            "--max-font", "64",
            "--coloring", "single",
            "--fg-color", "#1E3A8A"
        ]);

        exitCode.Should().Be(0);
        singleExitCode.Should().Be(0);
        File.Exists(outputPath).Should().BeTrue();

        using var bitmap = new Bitmap(outputPath);
        bitmap.RawFormat.Should().Be(ImageFormat.Png);
        bitmap.Size.Should().Be(new Size(500, 400));
        HasPixelWithColor(bitmap, ColorTranslator.FromHtml("#1E3A8A")).Should().BeTrue();
        HasPixelWithColor(bitmap, ColorTranslator.FromHtml("#94A3B8")).Should().BeTrue();
        File.ReadAllBytes(outputPath).Should().NotEqual(File.ReadAllBytes(singleOutputPath));
    }

    [Test]
    public void CliMain_ShouldGenerateBmpFromHtmlWithCustomPalette()
    {
        var inputPath = CreateSampleHtmlFile("page.htm");
        var outputPath = Path.Combine(tempDir, "palette-seed7.bmp");
        var differentSeedPath = Path.Combine(tempDir, "palette-seed8.bmp");

        var exitCode = Program.Main([
            "--input", inputPath,
            "--output", outputPath,
            "--min-font", "28",
            "--max-font", "48",
            "--coloring", "palette",
            "--palette", "#1D3557,#457B9D,#E63946",
            "--coloring-seed", "7"
        ]);

        var differentSeedExitCode = Program.Main([
            "--input", inputPath,
            "--output", differentSeedPath,
            "--min-font", "28",
            "--max-font", "48",
            "--coloring", "palette",
            "--palette", "#1D3557,#457B9D,#E63946",
            "--coloring-seed", "8"
        ]);

        exitCode.Should().Be(0);
        differentSeedExitCode.Should().Be(0);
        File.Exists(outputPath).Should().BeTrue();

        using var bitmap = new Bitmap(outputPath);
        bitmap.RawFormat.Should().Be(ImageFormat.Bmp);

        var matchedPaletteColors = new[] { "#1D3557", "#457B9D", "#E63946" }
            .Select(ColorTranslator.FromHtml)
            .Count(color => HasPixelWithColor(bitmap, color));

        matchedPaletteColors.Should().BeGreaterThanOrEqualTo(2);
        File.ReadAllBytes(differentSeedPath).Should().NotEqual(File.ReadAllBytes(outputPath));
    }

    [Test]
    public void CliMain_ShouldReturnNonZeroExitCode_WhenSecondaryColorIsInvalid()
    {
        var inputPath = CreateSampleWordsFile("cli-invalid-secondary.txt");
        var outputPath = Path.Combine(tempDir, "cloud.png");

        var exitCode = Program.Main([
            "--input", inputPath,
            "--output", outputPath,
            "--coloring", "frequency",
            "--secondary-color", "NotARealColor"
        ]);

        exitCode.Should().Be(1);
        File.Exists(outputPath).Should().BeFalse();
    }

    [Test]
    public void CliMain_ShouldReturnNonZeroExitCode_WhenPaletteIsInvalid()
    {
        var inputPath = CreateSampleWordsFile("cli-invalid-palette.txt");
        var outputPath = Path.Combine(tempDir, "cloud.png");

        var exitCode = Program.Main([
            "--input", inputPath,
            "--output", outputPath,
            "--coloring", "palette",
            "--palette", "NotARealColor"
        ]);

        exitCode.Should().Be(1);
        File.Exists(outputPath).Should().BeFalse();
    }

    private string CreateSampleHtmlFile(string fileName)
    {
        var path = Path.Combine(tempDir, fileName);
        File.WriteAllText(
            path,
            """
            <html>
              <head><style>body { color: red; }</style></head>
              <body>
                <h1>Injection</h1>
                <p>Container</p>
                <p>Pipeline</p>
                <p>Cloud</p>
                <p>the</p>
                <script>ignoredScriptWord();</script>
              </body>
            </html>
            """);
        return path;
    }

    private string CreateSampleDocxFile(string fileName)
    {
        var path = Path.Combine(tempDir, fileName);
        const string documentXml =
            """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main">
              <w:body>
                <w:p><w:r><w:t>Architecture</w:t></w:r></w:p>
                <w:p><w:r><w:t>Architecture</w:t></w:r></w:p>
                <w:p><w:r><w:t>Architecture</w:t></w:r></w:p>
                <w:p><w:r><w:t>MediumWord</w:t></w:r></w:p>
                <w:p><w:r><w:t>MediumWord</w:t></w:r></w:p>
                <w:p><w:r><w:t>Dependency</w:t></w:r></w:p>
                <w:p><w:r><w:t>the</w:t></w:r></w:p>
              </w:body>
            </w:document>
            """;

        using var fileStream = File.Create(path);
        using var archive = new ZipArchive(fileStream, ZipArchiveMode.Create);
        var entry = archive.CreateEntry("word/document.xml");
        using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
        writer.Write(documentXml);

        return path;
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

    private static bool HasDrawnForegroundPixels(Bitmap bitmap, Color background, int tolerance = 0) =>
        HasPixelMatching(bitmap, pixel =>
            Math.Abs(pixel.R - background.R) > tolerance
            || Math.Abs(pixel.G - background.G) > tolerance
            || Math.Abs(pixel.B - background.B) > tolerance);

    private static bool HasPixelWithColor(Bitmap bitmap, Color targetColor, int tolerance = 15) =>
        HasPixelMatching(bitmap, pixel =>
            Math.Abs(pixel.R - targetColor.R) <= tolerance
            && Math.Abs(pixel.G - targetColor.G) <= tolerance
            && Math.Abs(pixel.B - targetColor.B) <= tolerance);

    private static bool HasPixelMatching(Bitmap bitmap, Func<Color, bool> predicate)
    {
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (predicate(bitmap.GetPixel(x, y)))
                    return true;
            }
        }

        return false;
    }
}
