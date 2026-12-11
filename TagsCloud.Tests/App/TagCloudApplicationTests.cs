using FluentAssertions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloud.App;
using TagsCloud.Rendering;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Tests.App;

public class TagCloudApplicationTests
{
    private DirectoryInfo _directory = null!;

    [SetUp]
    public void SetUp() => _directory = Directory.CreateTempSubdirectory();

    [TearDown]
    public void TearDown() => _directory.Delete(recursive: true);

    [Test]
    public void Generate_SameInputWithDifferentSettings_ReturnsIndependentImages()
    {
        var input = Path.Combine(_directory.FullName, "words.txt");
        File.WriteAllText(input, "кот собака");
        var settings = new AppSettings(false,
            TagCloudApplication.DefaultShape,
            new TagSettings("Arial", 20, 40, 0),
            new ImageSettings(10, Color.White),
            [PartOfSpeech.Noun],
            TagCloudApplication.DefaultScheme,
            Color.Red);

        using var first = TagCloudApplication.Generate(input, settings);
        using var second = TagCloudApplication.Generate(input, settings with
        {
            CloudShape = "heart",
            Compact = true,
            Image = settings.Image with { Background = Color.Blue }
        });

        first[0, 0].Should().Be(Color.White.ToPixel<Rgba32>());
        second[0, 0].Should().Be(Color.Blue.ToPixel<Rgba32>());
    }
}
