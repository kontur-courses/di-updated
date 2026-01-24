using FluentAssertions;
using NUnit.Framework;
using System.Drawing;
using TagCloudContainer;

namespace TagCloudContainerTests;

public class TagCloudIntegrationTests
{
    private string _outputFilePath = null!;

    [SetUp]
    public void SetUp()
    {
        _outputFilePath = Path.Combine(
            Path.GetTempPath(),
            $"{Guid.NewGuid()}.png"
        );
    }

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_outputFilePath))
            File.Delete(_outputFilePath);
    }

    [Test]
    public void Generator_ShouldCreateNonEmptyImage()
    {
        var output = Path.GetTempFileName() + ".png";

        var settings = new TagCloudSettings
        {
            InputFilePath = CreateTestInput(),
            OutputFilePath = output
        };

        var generator = CreateRealGenerator(settings);

        generator.Generate();

        File.Exists(output).Should().BeTrue();
        new FileInfo(output).Length.Should().BeGreaterThan(0);
    }
    
    private static TagCloudGenerator CreateRealGenerator(TagCloudSettings settings)
    {
        var fileReader = new TxtFileReader();

        var processor = new WordProcessingPipeline(
            new LowercaseProcessor(),
            new BoringWordFilter(new[] { "and", "or", "the" })
        );

        var analyzer = new WordFrequencyAnalyzer();

        var layouter = new CircularCloudLayouterAdapter();

        var visualizer = new TagCloudRenderer();

        var palette = new GradientPalette(
            new GradientPaletteConfiguration
            {
                BaseColor = Color.Blue
            }
        );

        var fontSizeStrategy = new LinearFontSizeStrategy(
            min: 12,
            max: 48
        );

        var textMeasurer = new TextMeasurer();

        return new TagCloudGenerator(
            settings,
            fileReader,
            processor,
            analyzer,
            layouter,
            visualizer,
            palette,
            fontSizeStrategy,
            textMeasurer
        );
    }

    private string CreateTestInput()
    {
        var path = Path.GetTempFileName();

        File.WriteAllLines(path, new[]
        {
            "apple",
            "banana",
            "apple",
            "orange"
        });

        return path;
    }
}