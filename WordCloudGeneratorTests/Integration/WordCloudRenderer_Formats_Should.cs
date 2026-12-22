using System;
using System.Collections.Generic;
using System.IO;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using WordCloudGenerator.Building;
using WordCloudGenerator.Rendering;

namespace WordCloudGeneratorTests.Integration
{
    [TestFixture]
    public class WordCloudRenderer_Formats_Should
    {
        private string tempDir;

        [SetUp]
        public void SetUp()
        {
            tempDir = Path.Combine(Path.GetTempPath(), $"fmt-{Guid.NewGuid():N}");
            Directory.CreateDirectory(tempDir);
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }

        [TestCase("cloud.png")]
        [TestCase("cloud.jpg")]
        [TestCase("cloud.jpeg")]
        [TestCase("cloud.bmp")]
        public void Render_ByExtension_SavesNonEmptyFile(string fileName)
        {
            var path = Path.Combine(tempDir, fileName);
            var renderer = new WordCloudRenderer(
                new RandomPaletteScheme(new[] { Color.Blue, Color.Red }),
                new ImageEncoderResolver());

            var layouts = new List<WordLayout>
            {
                new("кот", 3, new RectangleF(0, 0, 100, 40), 30),
                new("собака", 2, new RectangleF(100, 0, 120, 30), 20),
            };

            var settings = new WordCloudRenderSettings
            {
                Padding = 10,
                BackgroundColor = Color.White,
                ColorSeed = 42,
                Font = new FontSettings
                {
                    Family = "Arial",
                    MinSize = 10,
                    MaxSize = 40,
                    DefaultColor = Color.Black,
                },
            };

            renderer.Render(layouts, settings, path);

            File.Exists(path).Should().BeTrue();
            new FileInfo(path).Length.Should().BeGreaterThan(0);
        }

        [Test]
        public void Render_UnsupportedExtension_Throws()
        {
            var path = Path.Combine(tempDir, "cloud.gif");
            var renderer = new WordCloudRenderer(
                new RandomPaletteScheme(new[] { Color.Blue }),
                new ImageEncoderResolver());

            var layouts = new List<WordLayout>
            {
                new("кот", 3, new RectangleF(0, 0, 100, 40), 30),
            };

            var settings = new WordCloudRenderSettings
            {
                Padding = 10,
                BackgroundColor = Color.White,
                ColorSeed = 42,
                Font = new FontSettings
                {
                    Family = "Arial",
                    MinSize = 10,
                    MaxSize = 40,
                    DefaultColor = Color.Black,
                },
            };

            renderer.Invoking(r => r.Render(layouts, settings, path))
                .Should().Throw<NotSupportedException>();
        }
    }
}