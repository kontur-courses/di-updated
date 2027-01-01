using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System.Text;
using Document = TagsCloud.Core.Models.Document;

namespace TagsCloud.Core.Converters;

public class HtmlDocumentConverter : IDocumentConverter
{
    private static readonly HashSet<string> IgnoredContentTags = new(StringComparer.Ordinal)
    {
        "script", "style", "noscript"
    };

    private static readonly HashSet<string> BlockTags = new(StringComparer.Ordinal)
    {
        "address", "article", "aside", "blockquote", "br", "dd", "div", "dl", "dt",
        "figcaption", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6",
        "header", "hr", "li", "main", "nav", "ol", "p", "pre", "section",
        "table", "tbody", "td", "tfoot", "th", "thead", "tr", "ul"
    };

    public IReadOnlyCollection<string> SupportedExtensions { get; } = [".html", ".htm"];

    public Document Convert(Stream stream)
    {
        var html = StreamDocumentReader.ReadAllText(stream);
        using var dom = new HtmlParser().ParseDocument(html);

        if (dom.Body is null)
            return new([]);

        var builder = new StringBuilder();
        ExtractText(dom.Body, builder);

        var lines = builder.ToString()
                           .Replace('\u00A0', ' ')
                           .Split('\n')
                           .Select(line => line.Trim())
                           .Where(line => line.Length > 0)
                           .ToList();

        return new(lines);
    }

    private static void ExtractText(INode node, StringBuilder builder)
    {
        if (node is IText text)
        {
            builder.Append(text.Data);
            return;
        }

        if (node is not IElement element || IgnoredContentTags.Contains(element.LocalName))
            return;

        var isBlock = BlockTags.Contains(element.LocalName);

        if (isBlock)
            builder.Append('\n');

        foreach (var child in element.ChildNodes)
            ExtractText(child, builder);

        if (isBlock)
            builder.Append('\n');
    }
}