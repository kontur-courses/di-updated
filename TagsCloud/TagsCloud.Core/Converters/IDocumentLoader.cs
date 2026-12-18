using TagsCloud.Core.Models;

namespace TagsCloud.Core.Converters;

public interface IDocumentLoader
{
    Document Load(string filePath);
}
