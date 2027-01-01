using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering.Exporters;

public interface ICloudExporter
{
    IReadOnlyCollection<string> SupportedExtensions { get; }
    byte[] Export(CloudLayout layout, CloudGenerationSettings settings);
}
