using System.Drawing;
using Autofac;
using FluentAssertions;
using TagCloud.DI;
using TagCloud.Models;

namespace TagCloud.Tests;

[TestFixture]
public class TagCloudIntegrationTests
{
    private string wordsPath;
    private string stopwordsPath;
    private string outputPath;

    [SetUp]
    public void SetUp()
    {
        wordsPath = Path.GetTempFileName();
        stopwordsPath = Path.GetTempFileName();
        outputPath = Path.Combine(Path.GetTempPath(), "cloud.png");

        File.WriteAllLines(wordsPath, new[]
        {
            "hello", "world", "hello", "tag", "cloud"
        });

        File.WriteAllLines(stopwordsPath, new[] { "tag" });
    }

    [Test]
    public void Pipeline_ShouldGenerateNonEmptyImage()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule(new TagCloudModule(wordsPath, stopwordsPath));
        var container = builder.Build();

        var generator = container.Resolve<TagCloudGenerator>();

        var config = new TagCloudVisualizationConfig
        {
            CanvasWidth = 800,
            CanvasHeight = 800,
            ShapeFillColor = Color.Blue,
            ShapeBorderColor = Color.White
        };

        generator.Generate(outputPath, config);

        File.Exists(outputPath).Should().BeTrue();
        new FileInfo(outputPath).Length.Should().BeGreaterThan(100);
    }
}
