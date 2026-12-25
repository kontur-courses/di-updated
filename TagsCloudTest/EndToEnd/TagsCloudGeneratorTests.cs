using Autofac;
using Autofac.Core;
using FluentAssertions;
using System.Drawing;
using TagsCloudVisualization;
using TagsCloudVisualization.Visualisation.Abstraction;
using TagsCloudVisualization.WordWorker.Abstraction;
using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudTest.EndToEnd
{

    [TestFixture]
    public class TagsCloudGeneratorTests
    {
        private static readonly Size ImageSize = new(600, 400);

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
        public void Generate_PngOutput_WritesPngOfConfiguredSize()
        {
            var settings = CreateSettings("кот\nпёс\nкот", "cloud.png");

            Generate(settings);

            File.ReadAllBytes(settings.OutputPath).Take(4).Should().Equal(0x89, 0x50, 0x4E, 0x47);
            using var image = Image.FromFile(settings.OutputPath);
            image.Size.Should().Be(ImageSize);
        }

        [TestCase("cloud.jpg")]
        [TestCase("cloud.jpeg")]
        [TestCase("CLOUD.JPG")]
        public void Generate_JpegExtension_WritesJpeg(string fileName)
        {
            var settings = CreateSettings("кот\nпёс\nкот", fileName);

            Generate(settings);

            File.ReadAllBytes(settings.OutputPath).Take(3).Should().Equal(0xFF, 0xD8, 0xFF);
        }

        [Test]
        public void Generate_UnsupportedExtension_Throws()
        {
            var settings = CreateSettings("кот", "cloud.gif");

            Action generate = () => Generate(settings);

            generate.Should().Throw<NotSupportedException>().WithMessage("*.gif*");
        }

        [Test]
        public void Generate_UnsupportedExtension_FailsBeforeRendering()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("кот", "cloud.gif");

            Action generate = () => Generate(settings, builder => builder.RegisterInstance(spy).As<IImageRenderer>());

            generate.Should().Throw<NotSupportedException>();
            spy.Words.Should().BeEmpty();
        }

        [Test]
        public void Generate_SameContainer_CanSaveToDifferentFormats()
        {
            var settings = CreateSettings("кот\nпёс\nкот", "unused.png");
            var pngPath = Path.Combine(directory, "first.png");
            var jpgPath = Path.Combine(directory, "second.jpg");
            var builder = new ContainerBuilder();
            builder.RegisterModule(new TagsCloudModule(settings));
            using var container = builder.Build();
            var generator = container.Resolve<TagsCloudGenerator>();

            generator.Generate(settings.InputPath, pngPath);
            generator.Generate(settings.InputPath, jpgPath);

            File.ReadAllBytes(pngPath).Take(4).Should().Equal(0x89, 0x50, 0x4E, 0x47);
            File.ReadAllBytes(jpgPath).Take(3).Should().Equal(0xFF, 0xD8, 0xFF);
        }

        [Test]
        public void Generate_RandomColoring_WritesImage()
        {
            var settings = CreateSettings("кот\nпёс\nдом", "cloud.png") with
            {
                Coloring = "random",
                TextColors = "Red, #00AA00, Blue"
            };

            Generate(settings);

            File.Exists(settings.OutputPath).Should().BeTrue();
        }

        [Test]
        public void Generate_UnknownColoring_Throws()
        {
            var settings = CreateSettings("кот", "cloud.png") with { Coloring = "rainbow" };

            Action generate = () => Generate(settings);

            generate.Should().Throw<DependencyResolutionException>();
        }

        [Test]
        public void Generate_WordsAreLowerCasedAndUnique()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("Кот\nкот\nКОТ\nпёс", "cloud.png");

            Generate(settings, builder => builder.RegisterInstance(spy).As<IImageRenderer>());

            spy.Words.Select(word => word.Text).Should().Equal("кот", "пёс");
        }

        [Test]
        public void Generate_MoreFrequentWord_GetsLargerFont()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("кот\nпёс\nкот\nкот", "cloud.png");

            Generate(settings, builder => builder.RegisterInstance(spy).As<IImageRenderer>());

            var cat = spy.Words.Single(word => word.Text == "кот");
            var dog = spy.Words.Single(word => word.Text == "пёс");
            cat.Frequency.Should().Be(3);
            cat.FontSize.Should().BeGreaterThan(dog.FontSize);
        }

        [Test]
        public void Generate_BundledStopWords_AreNotInCloud()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("и\nв\nкот", "cloud.png");

            Generate(settings, builder => builder.RegisterInstance(spy).As<IImageRenderer>());

            spy.Words.Select(word => word.Text).Should().Equal("кот");
        }

        [Test]
        public void Generate_CustomStopWordsFile_ReplacesBundledList()
        {
            var spy = new SpyRenderer();
            var stopWordsPath = Path.Combine(directory, "stop.txt");
            File.WriteAllText(stopWordsPath, "пёс\n");
            var settings = CreateSettings("кот\nпёс\nи", "cloud.png") with { StopWordsPath = stopWordsPath };

            Generate(settings, builder => builder.RegisterInstance(spy).As<IImageRenderer>());

            spy.Words.Select(word => word.Text).Should().BeEquivalentTo("кот", "и");
        }

        [Test]
        public void Generate_WithBaseForm_MergesWordFormsIntoOneWord()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("Кошки\nкошка\nКОШКУ\nдомами", "cloud.png") with
            {
                Transformers = "lower,base-form"
            };

            Generate(settings, builder => builder.RegisterInstance(spy).As<IImageRenderer>());

            spy.Words.Select(word => (word.Text, word.Frequency))
                .Should().Equal(("кошка", 3), ("дом", 1));
        }

        [Test]
        public void Generate_WithoutBaseForm_KeepsWordFormsSeparate()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("кошки\nкошка", "cloud.png");

            Generate(settings, builder => builder.RegisterInstance(spy).As<IImageRenderer>());

            spy.Words.Select(word => word.Text).Should().BeEquivalentTo("кошки", "кошка");
        }

        [Test]
        public void Generate_UnknownTransformer_Throws()
        {
            var settings = CreateSettings("кот", "cloud.png") with { Transformers = "lower,reverse" };

            Action generate = () => Generate(settings);

            generate.Should().Throw<DependencyResolutionException>();
        }

        [Test]
        public void Generate_ExtraFileFormatReader_IsChosenByInputExtension()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("", "cloud.png") with { InputPath = "words.fake" };

            Generate(settings, builder =>
            {
                builder.RegisterInstance(new FakeFormatReader("кот\nпёс")).As<IFileFormatReader>();
                builder.RegisterInstance(spy).As<IImageRenderer>();
            });

            spy.Words.Select(word => word.Text).Should().BeEquivalentTo("кот", "пёс");
        }

        [Test]
        public void Generate_ExtraFileFormatReader_DoesNotBreakTxtFiles()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("дом\nдом", "cloud.png");

            Generate(settings, builder =>
            {
                builder.RegisterInstance(new FakeFormatReader("кот")).As<IFileFormatReader>();
                builder.RegisterInstance(spy).As<IImageRenderer>();
            });

            spy.Words.Select(word => word.Text).Should().Equal("дом");
        }

        [Test]
        public void Generate_UnsupportedInputFormat_Throws()
        {
            var settings = CreateSettings("", "cloud.png") with { InputPath = "words.pdf" };

            Action generate = () => Generate(settings);

            generate.Should().Throw<NotSupportedException>().WithMessage("*.pdf*");
        }

        [Test]
        public void Generate_ExtraFilters_WordMustPassAllOfThem()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("кот\nслон\nносорог\nобезьяна", "cloud.png");

            Generate(settings, builder =>
            {
                builder.RegisterInstance(new DelegateFilter(word => word.Length >= 4)).As<IWordFilter>();
                builder.RegisterInstance(new DelegateFilter(word => !word.Contains('р'))).As<IWordFilter>();
                builder.RegisterInstance(spy).As<IImageRenderer>();
            });

            spy.Words.Select(word => word.Text).Should().BeEquivalentTo("слон", "обезьяна");
        }

        [Test]
        public void Generate_ExtraFilter_DoesNotDisableStopWords()
        {
            var spy = new SpyRenderer();
            var settings = CreateSettings("и\nкот", "cloud.png");

            Generate(settings, builder =>
            {
                builder.RegisterInstance(new DelegateFilter(_ => true)).As<IWordFilter>();
                builder.RegisterInstance(spy).As<IImageRenderer>();
            });

            spy.Words.Select(word => word.Text).Should().Equal("кот");
        }

        [Test]
        public void Generate_ManyWords_RectanglesDoNotIntersect()
        {
            var spy = new SpyRenderer();
            var text = string.Join("\n", Enumerable.Range(1, 40)
                .SelectMany(i => Enumerable.Repeat($"слово{i}", 1 + i % 7)));
            var settings = CreateSettings(text, "cloud.png");

            Generate(settings, builder => builder.RegisterInstance(spy).As<IImageRenderer>());

            var rectangles = spy.Words.Select(word => word.Rect).ToList();
            spy.Words.Should().HaveCount(40);
            var intersecting = rectangles
                .SelectMany((first, i) => rectangles.Skip(i + 1), (first, second) => (first, second))
                .Where(pair => pair.first.IntersectsWith(pair.second));
            intersecting.Should().BeEmpty();
        }

        [Test]
        public void Generate_CalledTwice_GivesSameLayout()
        {
            var first = new SpyRenderer();
            var second = new SpyRenderer();
            var settings = CreateSettings("кот\nпёс\nкот\nдом\nдом\nдом", "cloud.png");

            Generate(settings, builder => builder.RegisterInstance(first).As<IImageRenderer>());
            Generate(settings, builder => builder.RegisterInstance(second).As<IImageRenderer>());

            second.Words.Should().Equal(first.Words);
        }

        private AppSettings CreateSettings(string text, string outputFileName)
        {
            var inputPath = Path.Combine(directory, "input.txt");
            File.WriteAllText(inputPath, text);

            return TestSettings.Create(ImageSize) with
            {
                InputPath = inputPath,
                OutputPath = Path.Combine(directory, outputFileName)
            };
        }

        private static void Generate(AppSettings settings, Action<ContainerBuilder>? customize = null)
        {
            var builder = new ContainerBuilder();
            builder.RegisterModule(new TagsCloudModule(settings));
            customize?.Invoke(builder);

            using var container = builder.Build();
            container.Resolve<TagsCloudGenerator>().Generate();
        }

        private sealed class FakeFormatReader : IFileFormatReader
        {
            private readonly string content;

            public FakeFormatReader(string content) => this.content = content;

            public IReadOnlyCollection<string> SupportedExtensions { get; } = [".fake"];

            public string Read(string filePath) => content;
        }

        private sealed class DelegateFilter : IWordFilter
        {
            private readonly Func<string, bool> isAllowed;

            public DelegateFilter(Func<string, bool> isAllowed) => this.isAllowed = isAllowed;

            public bool IsAllowed(string word) => isAllowed(word);
        }

        private sealed class SpyRenderer : IImageRenderer
        {
            public IReadOnlyList<PlacedWord> Words { get; private set; } = Array.Empty<PlacedWord>();

            public Image Render(IReadOnlyList<PlacedWord> words, IColoringStrategy coloring)
            {
                Words = words;
                return new Bitmap(10, 10);
            }
        }
    }
}
