using Pure.DI;
using System.Diagnostics;
using TagsCloudContainer.FileReaders;
using TagsCloudContainer;
using TagsCloudContainer.Abstractions;

namespace TagsCloudConsoleVisualizator;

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
        .Root<App>("App");

    public void Dispose()
    {
    }
}
