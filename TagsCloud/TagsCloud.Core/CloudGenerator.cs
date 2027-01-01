using TagsCloud.Core.Common;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering.Exporters;

namespace TagsCloud.Core;

public class CloudGenerator(
    IFontSizeCalculator fontSizeCalculator,
    ICloudLayoutBuilder layoutBuilder,
    IEnumerable<ICloudExporter> exporters) : ICloudGenerator
{
    private readonly StrategyRegistry<ICloudExporter> exporters = TagsCloudRegistries.CreateExporters(exporters);

    public byte[] Generate(IReadOnlyList<WordFrequency> words, CloudGenerationSettings settings)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(settings.OutputFormat);

        var exporter = exporters.Resolve(FileExtensionNormalizer.Normalize(settings.OutputFormat));
        var weightedWords = fontSizeCalculator.Calculate(words, settings.MinFontSize, settings.MaxFontSize);
        var layout = layoutBuilder.Build(weightedWords, settings);

        return exporter.Export(layout, settings);
    }
}
