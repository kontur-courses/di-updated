using Autofac;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using System;
using System.IO;
using WordCloudGenerator;
using WordCloudGenerator.Building;
using WordCloudGenerator.Building.Interfaces;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Rendering.Interfaces;

namespace WordCloudGeneratorTests.Integration
{
    [TestFixture]
    public class WordCloudEndToEnd_Should
    {
        private string inputPath;
        private string outputPath;

        [SetUp]
        public void SetUp()
        {
            inputPath = Path.Combine(Path.GetTempPath(), $"in-{Guid.NewGuid():N}.txt");
            outputPath = Path.Combine(Path.GetTempPath(), $"out-{Guid.NewGuid():N}.png");
            File.WriteAllLines(inputPath, ["кот", "кот", "собака", "мышь"]);
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(inputPath)) File.Delete(inputPath);
            if (File.Exists(outputPath)) File.Delete(outputPath);
        }

        [Test]
        public void FullPipeline_ThroughAutofac_SavesPng()
        {
            var builder = new ContainerBuilder();
            builder.RegisterModule<WordCloudModule>();
            using var container = builder.Build();

            var cloudBuilder = container.Resolve<IWordCloudBuilder>();
            var renderer = container.Resolve<IWordCloudRenderer>();

            var settings = new WordCloudSettings
            {
                SourcePath = inputPath,
                OutputPath = outputPath,
                Center = new PointF(0, 0),
                Render = new WordCloudRenderSettings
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
                },
            };

            var layouts = cloudBuilder.Build(settings);
            renderer.Render(layouts, settings.Render, outputPath);

            layouts.Should().NotBeEmpty();
            File.Exists(outputPath).Should().BeTrue();
            new FileInfo(outputPath).Length.Should().BeGreaterThan(0);
        }
    }
}