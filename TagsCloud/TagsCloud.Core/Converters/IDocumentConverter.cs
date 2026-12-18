using TagsCloud.Core.Models;

namespace TagsCloud.Core.Converters;

public interface IDocumentConverter
{
    IReadOnlyCollection<string> SupportedExtensions { get; }
    Document Convert(Stream stream);
}