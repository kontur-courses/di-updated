using Autofac;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using System;
using System.IO;
using System.Linq;
using WordCloudGenerator;
using WordCloudGenerator.Building;
using WordCloudGenerator.Building.Interfaces;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Words;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGeneratorTests.Integration
{
    [TestFixture]
    public class CustomStopWords_Should
    {
        private string inputPath;
        private string stopWordsPath;

        [SetUp]
        public void SetUp()
        {
            inputPath = Path.Combine(Path.GetTempPath(), $"in-{Guid.NewGuid():N}.txt");
            stopWordsPath = Path.Combine(Path.GetTempPath(), $"stop-{Guid.NewGuid():N}.txt");

            File.WriteAllLines(inputPath, new[]
            {
                "кот", "кот", "кот",
                "собака", "собака",
                "мышь",
                "слово",
            });
            File.WriteAllLines(stopWordsPath, ["кот", "слово"]);
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(inputPath)) File.Delete(inputPath);
            if (File.Exists(stopWordsPath)) File.Delete(stopWordsPath);
        }

        [Test]
        public void Build_WithCustomStopWords_ExcludesThem()
        {
            var builder = new ContainerBuilder();
            builder.RegisterModule<WordCloudModule>();
            builder.Register(_ => new BoringWordsFilter(File.ReadAllLines(stopWordsPath)))
                .As<IWordFilter>()
                .SingleInstance();

            using var container = builder.Build();
            var cloudBuilder = container.Resolve<IWordCloudBuilder>();

            var settings = new WordCloudSettings
            {
                SourcePath = inputPath,
                OutputPath = Path.Combine(Path.GetTempPath(), "out.png"),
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

            layouts.Select(l => l.Word).Should().NotContain("кот");
            layouts.Select(l => l.Word).Should().NotContain("слово");
            layouts.Select(l => l.Word).Should().Contain("собака");
            layouts.Select(l => l.Word).Should().Contain("мышь");
        }
    }
}