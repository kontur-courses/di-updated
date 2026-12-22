using System;
using System.IO;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using WordCloudGenerator.Rendering;

namespace WordCloudGeneratorTests.Rendering
{
    [TestFixture]
    public class ImageEncoderResolver_Should
    {
        private ImageEncoderResolver resolver;
        private string tempDir;

        [SetUp]
        public void SetUp()
        {
            resolver = new ImageEncoderResolver();
            tempDir = Path.Combine(Path.GetTempPath(), $"enc-{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }

        [TestCase("file.png")]
        [TestCase("file.jpg")]
        [TestCase("file.jpeg")]
        [TestCase("file.bmp")]
        public void Resolve_KnownExtensions_ReturnsEncoder(string path)
        {
            resolver.Resolve(path).Should().NotBeNull();
        }

        [Test]
        public void Resolve_Png_ReturnsPngEncoder()
        {
            resolver.Resolve("file.png").Should().BeOfType<PngImageEncoder>();
        }

        [Test]
        public void Resolve_Jpg_ReturnsJpegEncoder()
        {
            resolver.Resolve("file.jpg").Should().BeOfType<JpegImageEncoder>();
        }

        [Test]
        public void Resolve_Bmp_ReturnsBmpEncoder()
        {
            resolver.Resolve("file.bmp").Should().BeOfType<BmpImageEncoder>();
        }

        [Test]
        public void Resolve_CaseInsensitiveExtension()
        {
            resolver.Resolve("FILE.PNG").Should().BeOfType<PngImageEncoder>();
        }

        [Test]
        public void Resolve_UnsupportedExtension_Throws()
        {
            resolver.Invoking(r => r.Resolve("file.gif"))
                .Should().Throw<NotSupportedException>();
        }

        [Test]
        public void Resolve_NoExtension_Throws()
        {
            resolver.Invoking(r => r.Resolve("file"))
                .Should().Throw<NotSupportedException>();
        }

        [Test]
        public void Save_ThroughResolver_CreatesNonEmptyFile()
        {
            var path = Path.Combine(tempDir, "out.png");
            using var image = new Image<Rgba32>(10, 10);

            resolver.Resolve(path).Save(image, path);

            File.Exists(path).Should().BeTrue();
            new FileInfo(path).Length.Should().BeGreaterThan(0);
        }
    }
}