using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Generation;
using TagsCloudContainer.Core.Installers;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;
using Zenject;

namespace TagsCloudContainer.Tests.Generation;

[TestFixture]
public class TagCloudGeneratorTests
{
    private static readonly string[] words =
    [
        "Облако", "облако", "облако", "тег", "тег", "и", "в", "слово", "контейнер", "Контейнер"
    ];

    private ITagCloudGenerator generator = null!;
    private string directory = null!;
    private string inputPath = null!;

    [SetUp]
    public void SetUp()
    {
        var container = new DiContainer();
        TagCloudInstaller.Install(container);
        generator = container.Resolve<ITagCloudGenerator>();

        directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);
        inputPath = Path.Combine(directory, "words.txt");
        File.WriteAllLines(inputPath, words);
    }

    [TearDown]
    public void TearDown()
    {
        Directory.Delete(directory, recursive: true);
    }

    [Test]
    public void Generate_ShouldSavePngOfRequestedSize_Test()
    {
        var outputPath = Path.Combine(directory, "cloud.png");
        var settings = CreateSettings(LayoutSettings.Default, new Size(400, 300));

        generator.Generate(new TagCloudRequest(inputPath, outputPath, settings));

        using var image = new Bitmap(outputPath);
        image.RawFormat
            .Should()
            .Be(ImageFormat.Png);
        
        image.Size
            .Should()
            .Be(new Size(400, 300));
    }

    [Test]
    public void Generate_ShouldThrow_WhenAllWordsAreBoring_Test()
    {
        File.WriteAllLines(inputPath, ["и", "в", " ", "Он"]);
        var request = new TagCloudRequest(inputPath, Path.Combine(directory, "cloud.png"), TagCloudSettings.Default);

        var generate = () => generator.Generate(request);

        generate
            .Should()
            .Throw<InvalidOperationException>()
            .WithMessage($"File '{inputPath}' hasn't got words left after preprocessing");
    }

    [Test]
    public void Generate_ShouldThrowAndNotCreateFile_WhenOutputFormatIsNotSupported_Test()
    {
        var outputPath = Path.Combine(directory, "cloud.gif");
        var request = new TagCloudRequest(inputPath, outputPath, TagCloudSettings.Default);

        var generate = () => generator.Generate(request);

        generate
            .Should()
            .Throw<NotSupportedException>();
        File.Exists(outputPath)
            .Should()
            .BeFalse();
    }

    private static TagCloudSettings CreateSettings(LayoutSettings layout, Size imageSize)
    {
        var render = new RenderSettings(imageSize, Color.White, [Color.DarkBlue], 
            RenderSettings.DefaultColorSchemeName);
        
        return new TagCloudSettings(PreprocessingSettings.Default, FontSettings.Default, layout, render);
    }
}
