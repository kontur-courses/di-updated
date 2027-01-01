using TagsCloud.Core.Converters;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Rendering.Colorers;
using TagsCloud.Core.Rendering.Exporters;
using TagsCloud.Core.WordExtractors;

namespace TagsCloud.Core.Common;

internal static class TagsCloudRegistries
{
    public static StrategyRegistry<IDocumentConverter> CreateConverters(IEnumerable<IDocumentConverter> converters) =>
        new(
            converters,
            converter => converter.SupportedExtensions,
            "File extension",
            FileExtensionNormalizer.Normalize);

    public static StrategyRegistry<IWordExtractor> CreateExtractors(IEnumerable<IWordExtractor> extractors) =>
        new(
            extractors,
            extractor => extractor.Mode,
            "Extraction mode");

    public static StrategyRegistry<ILayouterFactory> CreateLayouters(IEnumerable<ILayouterFactory> factories) =>
        new(
            factories,
            factory => factory.AlgorithmName,
            "Layout algorithm");

    public static StrategyRegistry<IWordColorer> CreateColorers(IEnumerable<IWordColorer> colorers) =>
        new(
            colorers,
            colorer => colorer.Name,
            "Coloring strategy");

    public static StrategyRegistry<ICloudExporter> CreateExporters(IEnumerable<ICloudExporter> exporters) =>
        new(
            exporters,
            exporter => exporter.SupportedExtensions,
            "Output format",
            FileExtensionNormalizer.Normalize);
}
