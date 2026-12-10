using FluentAssertions;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloud.Rendering.ImageSaving;

namespace TagsCloud.Rendering.Text;

[TestFixture]
public class ImageSaverTests
{
    private string _directory = null!;

    [SetUp]
    public void SetUp() => _directory = Directory.CreateTempSubdirectory().FullName;

    [TearDown]
    public void TearDown() => Directory.Delete(_directory, recursive: true);

    [TestCase(".png", new byte[] { 0x89, 0x50, 0x4E, 0x47 }, TestName = "png")]
    [TestCase(".jpg", new byte[] { 0xFF, 0xD8, 0xFF }, TestName = "jpg")]
    [TestCase(".bmp", new byte[] { 0x42, 0x4D }, TestName = "bmp")]
    public void Save_WritesFileInFormatOfExtension(string extension, byte[] signature)
    {
        var path = Path.Combine(_directory, "cloud" + extension);
        using var image = new Image<Rgba32>(10, 10);

        new ImageSaver().Save(image, path);

        File.ReadAllBytes(path).Take(signature.Length).Should().Equal(signature);
    }

    [Test]
    public void Save_UnknownExtension_Throws()
    {
        using var image = new Image<Rgba32>(10, 10);

        var act = () => new ImageSaver().Save(image, Path.Combine(_directory, "cloud.xyz"));

        act.Should().Throw<UnknownImageFormatException>();
    }
}