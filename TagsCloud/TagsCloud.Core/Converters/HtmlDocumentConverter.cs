using System.Net;
using System.Text;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Converters;

public class HtmlDocumentConverter : IDocumentConverter
{
    private static readonly string[] Extensions = [".html", ".htm"];

    private static readonly HashSet<string> IgnoredContentTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "head", "script", "style", "noscript"
    };

    private static readonly HashSet<string> BlockTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "address", "article", "aside", "blockquote", "br", "dd", "div", "dl", "dt",
        "figcaption", "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6",
        "header", "hr", "li", "main", "nav", "ol", "p", "pre", "section",
        "table", "tbody", "td", "tfoot", "th", "thead", "tr", "ul"
    };

    public IReadOnlyCollection<string> SupportedExtensions => Extensions;

    public Document Convert(Stream stream)
    {
        var html = StreamDocumentReader.ReadAllText(stream);
        var plainText = ExtractVisibleText(html);
        var decoded = WebUtility.HtmlDecode(plainText).Replace('\u00A0', ' ');

        var lines = decoded.Split(["\r\n", "\n", "\r"], StringSplitOptions.None)
                           .Select(line => line.Trim())
                           .Where(line => line.Length > 0)
                           .ToList();

        return new Document(lines);
    }

    private static string ExtractVisibleText(string html)
    {
        var builder = new StringBuilder(html.Length);
        var index = 0;

        while (index < html.Length)
        {
            var tagStart = html.IndexOf('<', index);

            if (tagStart < 0)
            {
                builder.Append(html, index, html.Length - index);
                break;
            }

            if (tagStart > index)
                builder.Append(html, index, tagStart - index);

            if (html.AsSpan(tagStart).StartsWith("<!--"))
            {
                index = SkipComment(html, tagStart);
                continue;
            }

            var tagEnd = FindTagEnd(html, tagStart);

            if (tagEnd < 0)
            {
                builder.Append('<');
                index = tagStart + 1;
                continue;
            }

            index = ProcessTag(html, tagStart, tagEnd, builder);
        }

        return builder.ToString();
    }

    private static int SkipComment(string html, int commentStart)
    {
        var commentEnd = html.IndexOf("-->", commentStart + 4, StringComparison.Ordinal);

        return commentEnd < 0 ? html.Length : commentEnd + 3;
    }

    private static int FindTagEnd(string html, int tagStart)
    {
        if (tagStart + 1 >= html.Length || !IsTagStartChar(html[tagStart + 1]))
            return -1;

        var quoteChar = '\0';

        for (var i = tagStart + 1; i < html.Length; i++)
        {
            var ch = html[i];

            if (quoteChar == '\0')
            {
                if (ch is '"' or '\'')
                    quoteChar = ch;
                else if (ch == '<')
                    return -1;
                else if (ch == '>')
                    return i;
            }
            else if (ch == quoteChar)
            {
                quoteChar = '\0';
            }
        }

        return -1;
    }

    private static bool IsTagStartChar(char ch) =>
        char.IsAsciiLetter(ch) || ch is '/' or '!' or '?';

    private static int ProcessTag(string html, int tagStart, int tagEnd, StringBuilder builder)
    {
        var inner = html.AsSpan(tagStart + 1, tagEnd - tagStart - 1).Trim();

        if (inner.IsEmpty || inner[0] is '!' or '?')
            return tagEnd + 1;

        var isClosingTag = inner[0] == '/';

        if (isClosingTag)
            inner = inner[1..].TrimStart();

        var isSelfClosing = inner.EndsWith("/");
        var tagName = ReadTagName(inner);

        if (!isClosingTag && !isSelfClosing && IgnoredContentTags.Contains(tagName))
            return SkipUntilClosingTag(html, tagEnd + 1, tagName);

        if (BlockTags.Contains(tagName))
            builder.Append('\n');

        return tagEnd + 1;
    }

    private static string ReadTagName(ReadOnlySpan<char> span)
    {
        var length = 0;

        while (length < span.Length && char.IsLetterOrDigit(span[length]))
            length++;

        return span[..length].ToString();
    }

    private static int SkipUntilClosingTag(string html, int searchStart, string tagName)
    {
        var index = searchStart;

        while (index < html.Length)
        {
            var closeStart = html.IndexOf("</", index, StringComparison.Ordinal);

            if (closeStart < 0)
                return html.Length;

            var nameStart = closeStart + 2;

            while (nameStart < html.Length && char.IsWhiteSpace(html[nameStart]))
                nameStart++;

            if (html.AsSpan(nameStart).StartsWith(tagName, StringComparison.OrdinalIgnoreCase))
            {
                var afterName = nameStart + tagName.Length;

                while (afterName < html.Length && char.IsWhiteSpace(html[afterName]))
                    afterName++;

                if (afterName < html.Length && html[afterName] == '>')
                    return afterName + 1;
            }

            index = closeStart + 2;
        }

        return html.Length;
    }
}
