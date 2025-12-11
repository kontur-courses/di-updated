using Pure.DI;

namespace TagsCloudVisualization;

internal partial class Composition
{
    private static readonly object _setup = DI.Setup("Composition")
        .Bind<IPointGenerator>().To<SpiralPointGenerator>()
        .Bind<IWordFilter>().To<BoringWordFilter>()
        .Bind<ICircularCloudLayouter>().To<CircularCloudLayouter>()
        .Bind<FileWordCounter>().To<FileWordCounter>()
        .Bind<WordFontSizeCalculator>().To<WordFontSizeCalculator>()
        .Bind<FileConverter>().To<FileConverter>()
        .Bind<Visualizer>().To<Visualizer>()
        .Root<TagCloudRunner>("Root");
}