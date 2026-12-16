using System.Drawing;
using FluentAssertions;
using TagsCloudVisualization.Visualisation.ImageSaver;

namespace TagsCloudTest.VisualisationTests
{
    [TestFixture]
    public class ImageSaverTests
    {
        private string directory = null!;

        [SetUp]
        public void CreateTempDirectory()
        {
            directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
        }

        [TearDown]
        public void DeleteTempDirectory() => Directory.Delete(directory, recursive: true);

        [Test]
        public void PngSaver_Save_WritesFileWithPngSignature()
        {
            var path = Path.Combine(directory, "cloud.png");
            using var image = new Bitmap(10, 10);

            new PngImageSaver().Save(image, path);

            File.ReadAllBytes(path).Take(4).Should().Equal(0x89, 0x50, 0x4E, 0x47);
        }

        [Test]
        public void JpegSaver_Save_WritesFileWithJpegSignature()
        {
            var path = Path.Combine(directory, "cloud.jpg");
            using var image = new Bitmap(10, 10);

            new JpegImageSaver().Save(image, path);

            File.ReadAllBytes(path).Take(3).Should().Equal(0xFF, 0xD8, 0xFF);
        }

        [Test]
        public void JpegSaver_LowerQuality_ProducesSmallerFile()
        {
            using var image = NoisyImage();
            var lowPath = Path.Combine(directory, "low.jpg");
            var highPath = Path.Combine(directory, "high.jpg");

            new JpegImageSaver(quality: 10).Save(image, lowPath);
            new JpegImageSaver(quality: 100).Save(image, highPath);

            new FileInfo(lowPath).Length.Should().BeLessThan(new FileInfo(highPath).Length);
        }

        [TestCase(0)]
        [TestCase(-5)]
        [TestCase(101)]
        public void JpegSaver_QualityOutOfRange_Throws(int quality)
        {
            Action create = () => new JpegImageSaver(quality);

            create.Should().Throw<ArgumentOutOfRangeException>();
        }

        [TestCase(1)]
        [TestCase(100)]
        public void JpegSaver_QualityOnBounds_IsAccepted(int quality)
        {
            Action create = () => new JpegImageSaver(quality);

            create.Should().NotThrow();
        }

        [Test]
        public void Savers_NullImage_Throw()
        {
            var path = Path.Combine(directory, "x");

            new Action(() => new PngImageSaver().Save(null!, path))
                .Should().Throw<ArgumentNullException>();
            new Action(() => new JpegImageSaver().Save(null!, path))
                .Should().Throw<ArgumentNullException>();
        }

        [TestCase("")]
        [TestCase("   ")]
        public void Savers_EmptyPath_Throw(string path)
        {
            using var image = new Bitmap(10, 10);

            new Action(() => new PngImageSaver().Save(image, path))
                .Should().Throw<ArgumentException>();
            new Action(() => new JpegImageSaver().Save(image, path))
                .Should().Throw<ArgumentException>();
        }

        private static Bitmap NoisyImage()
        {
            var random = new Random(1);
            var bitmap = new Bitmap(100, 100);
            for (var x = 0; x < bitmap.Width; x++)
                for (var y = 0; y < bitmap.Height; y++)
                    bitmap.SetPixel(x, y, Color.FromArgb(random.Next(256), random.Next(256), random.Next(256)));
            return bitmap;
        }
    }
}
