using TagsCloud.Core.Common;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Converters;

public class FileDocumentLoader(IEnumerable<IDocumentConverter> converters) : IDocumentLoader
{
    private readonly StrategyRegistry<IDocumentConverter> converters = TagsCloudRegistries.CreateConverters(converters);

    public Document Load(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Input file not found: '{filePath}'.", filePath);

        var converter = converters.Resolve(Path.GetExtension(filePath));

        using var stream = File.OpenRead(filePath);
        return converter.Convert(stream);
    }
}
