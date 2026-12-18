using TagsCloud.Core.Common;
using TagsCloud.Core.Converters;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.WordExtractors;

namespace TagsCloud.Core;

public class TagsCloudCapabilities(
    IEnumerable<IDocumentConverter> converters,
    IEnumerable<IWordExtractor> extractors,
    IEnumerable<ILayouterFactory> layouterFactories,
    IEnumerable<IWordColorer> colorers,
    IEnumerable<ICloudExporter> exporters) : ICloudCapabilities
{
    private readonly StrategyRegistry<IDocumentConverter> converters =
        TagsCloudRegistries.CreateConverters(converters);
    private readonly StrategyRegistry<IWordExtractor> extractors =
        TagsCloudRegistries.CreateExtractors(extractors);
    private readonly StrategyRegistry<ILayouterFactory> layouters =
        TagsCloudRegistries.CreateLayouters(layouterFactories);
    private readonly StrategyRegistry<IWordColorer> colorers =
        TagsCloudRegistries.CreateColorers(colorers);
    private readonly StrategyRegistry<ICloudExporter> exporters =
        TagsCloudRegistries.CreateExporters(exporters);

    public IReadOnlyCollection<string> InputExtensions => converters.Keys;
    public IReadOnlyCollection<string> ExtractionModes => extractors.Keys;
    public IReadOnlyCollection<string> LayoutAlgorithms => layouters.Keys;
    public IReadOnlyCollection<string> ColoringStrategies => colorers.Keys;
    public IReadOnlyCollection<string> OutputFormats => exporters.Keys;
}
