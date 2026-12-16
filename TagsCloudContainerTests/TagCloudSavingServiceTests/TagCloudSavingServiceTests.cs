using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudSavingService;

namespace TagsCloudContainerTests.TagCloudSavingServiceTests;

public class TagCloudSavingServiceTests
{
    private TagCloudSavingService _tagCloudSavingService;
    private TagCloudSaverSettings _settings;
    private string _testFileDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "TestFiles");

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        Directory.CreateDirectory(_testFileDir);
        _tagCloudSavingService = new TagCloudSavingService(new TagCloudSaver());
        _settings = new TagCloudSaverSettings
        {
            FontFamily = "Arial",
            ImageWidth = 300,
            ImageHeight = 300,
            BackgroundColor = Color.White,
            TextColor = Color.Black,
            OutputFilePath = _testFileDir,
            OutputFileName = "cloud",
            ImageFormat = ImageFormat.Png
        };
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        if (Directory.Exists(_testFileDir))
            Directory.Delete(_testFileDir, true);
    }

    [Test]
    public void Render_ReturnsBitmapWithExpectedSize()
    {
        var cloud = new[] { new RectangledWord("слово", new Rectangle(10, 20, 50, 30), 24) };
        using var bitmap = _tagCloudSavingService.Render(cloud, _settings);
        bitmap.Width.Should().Be(_settings.ImageWidth);
        bitmap.Height.Should().Be(_settings.ImageHeight);
    }

    [Test]
    public void Save_ShouldCreateOutputFile()
    {
        var cloud = new[] { new RectangledWord("слово", new Rectangle(10, 20, 50, 30), 24) };
        _tagCloudSavingService.Save(cloud, _settings);
        File.Exists(Path.Combine(_settings.OutputFilePath, _settings.OutputFileName + "." + _settings.ImageFormat.ToString().ToLowerInvariant()))
            .Should().BeTrue();
    }
}
