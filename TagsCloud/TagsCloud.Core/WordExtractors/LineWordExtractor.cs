using TagsCloud.Core.Models;

namespace TagsCloud.Core.WordExtractors;

public class LineWordExtractor : IWordExtractor
{
    public string Mode => "lines";

    public IEnumerable<string> Extract(Document document)
    {
        ArgumentNullException.ThrowIfNull(document);

        return document.Lines.Select(line => line.Trim());
    }
}
