using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Saving;

namespace TagsCloudContainer.Tests.Saving;

[TestFixture]
public class PngImageSaverTests
{
    private readonly PngImageSaver saver = new();
    private string filePath = null!;

    [SetUp]
    public void SetUp()
    {
        filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");
    }

    [TearDown]
    public void TearDown()
    {
        File.Delete(filePath);
    }

    [Test]
    public void Save_ShouldWritePngWithSameSizeAndPixels_Test()
    {
        using var image = new Bitmap(30, 20);
        image.SetPixel(5, 7, Color.Red);

        saver.Save(image, filePath);

        using var saved = new Bitmap(filePath);
        saved.RawFormat
            .Should()
            .Be(ImageFormat.Png);
        saved.Size
            .Should()
            .Be(new Size(30, 20));
        saved
            .GetPixel(5, 7)
            .Should()
            .Be(Color.FromArgb(Color.Red.ToArgb()));
    }

    [Test]
    public void Save_ShouldThrow_WhenDirectoryDoesNotExist_Test()
    {
        using var image = new Bitmap(1, 1);
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        var save = () => saver.Save(image, Path.Combine(directory, "cloud.png"));

        save
            .Should()
            .Throw<DirectoryNotFoundException>()
            .WithMessage($"Directory '{directory}' not found");
    }
}
