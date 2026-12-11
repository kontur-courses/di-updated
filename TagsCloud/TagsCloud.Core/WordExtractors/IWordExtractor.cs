using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordExtractors;

public interface IWordExtractor
{
    string Mode { get; }
    IEnumerable<string> Extract(Document document);
}
