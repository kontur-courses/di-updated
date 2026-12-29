using System;
using System.Collections.Generic;
using System.IO;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using WordCloudGenerator.Building;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Rendering.Interfaces;

namespace WordCloudGeneratorTests.Integration
{
    [TestFixture]
    public class WordCloudRenderer_Should
    {
        private string outputPath;

        [SetUp]
        public void SetUp()
        {
            outputPath = Path.Combine(
                Path.GetTempPath(),
                $"cloud-{Guid.NewGuid():N}.png");
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(outputPath)) File.Delete(outputPath);
        }

        [Test]
        public void Render_SavesNonEmptyPng()
        {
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
            var renderer = new WordCloudRenderer(
                new RandomPaletteScheme(new[] { Color.Blue, Color.Red }),
                new ImageEncoderResolver());

            renderer.Render(layouts, settings, outputPath);

            File.Exists(outputPath).Should().BeTrue();
            new FileInfo(outputPath).Length.Should().BeGreaterThan(0);
        }

        [Test]
        public void Render_EmptyLayouts_Throws()
        {
            var renderer = new WordCloudRenderer(
                new RandomPaletteScheme(new[] { Color.Blue }),
                new ImageEncoderResolver());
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

            renderer.Invoking(r => r.Render(new List<WordLayout>(), settings, outputPath))
                .Should().Throw<ArgumentException>();
        }
    }
}