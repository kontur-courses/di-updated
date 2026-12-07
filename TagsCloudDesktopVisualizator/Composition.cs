using Pure.DI;
using System.Diagnostics;
using TagsCloudContainer;
using TagsCloudContainer.Abstractions;
using TagsCloudContainer.FileReaders;
using TagsCloudDesktopVisualizator.Abstractions;

namespace TagsCloudDesktopVisualizator;

partial class Composition : IDisposable
{
    [Conditional("DI")]
    static void Setup() => DI.Setup(nameof(Composition))
        .Bind<IFileReader>().To<FileReader>()
        .Bind<IFileParser>(Tag.Unique).To<TxtFileParser, WordFileParser>()
        .Bind<IFileParser>().To<CompositeFileParser>()
        .Bind<IWordsHandler>().To<WordsHandler>()
        .Bind<IFontSizeCalculator>().To<FontSizeCalculator>()
        .Bind<IWordSizeCalculator>().To<WordSizeCalculator>()
        .Bind<IWordPlacer>().To<WordPlacer>()
        .Bind<ICircularCloudLayouterFactory>().To<CircularCloudLayouterFactory>()
        .Bind<ITagCloudSaver>().To<TagCloudSaver>()
        .Bind<ICloudGeneratorView>().As(Lifetime.Singleton).To<Form1>()
        .Bind<ICloudGeneratorController>().To<CloudGeneratorController>()
        .Bind<ICloudGenerationService>().To<CloudGenerationService>()
        .Root<WinFormsApplication>("App");
}
