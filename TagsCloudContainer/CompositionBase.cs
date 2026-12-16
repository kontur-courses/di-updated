using Pure.DI;
using System.Diagnostics;
using TagsCloudContainer.FileService.Abstractions;
using TagsCloudContainer.FileService.FileParsers;
using TagsCloudContainer.TagCloudSavingService;
using TagsCloudContainer.TagCloudSavingService.Abstractions;
using TagsCloudContainer.TagCloudService;
using TagsCloudContainer.TagCloudService.Abstractions;

namespace TagsCloudContainer;

public class CompositionBase
{
    [Conditional("DI")]
    static void Setup() => DI.Setup("TagsCloudContainer.CompositionBase", CompositionKind.Internal)
        .Bind<IFileParser>(Tag.Unique).To<TxtFileParser, DocsFileParser>()
        .Bind<IFileParser>().To<CompositeFileParser>()
        .Bind<IWordFrequencyCounter>().To<WordFrequencyCounter>()
        .Bind<IFontSizeCalculator>().To<FontSizeCalculator>()
        .Bind<IWordSizeCalculator>().To<WordSizeCalculator>()
        .Bind<IWordPlacer>().To<WordPlacer>()
        .Bind<ICircularCloudLayouterFactory>().To<CircularCloudLayouterFactory>()
        .Bind<ITagCloudSaver>().To<TagCloudSaver>()
        .Bind<IFileService>().To<TagsCloudContainer.FileService.FileService>()
        .Bind<ITagCloudService>().To<TagsCloudContainer.TagCloudService.TagCloudService>()
        .Bind<ITagCloudSavingService>().To<TagsCloudContainer.TagCloudSavingService.TagCloudSavingService>();
}
