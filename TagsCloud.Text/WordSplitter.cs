using System.Text.RegularExpressions;

namespace TagsCloud.Text;

internal static partial class WordSplitter
{
    [GeneratedRegex(@"\p{L}+(?:[-']\p{L}+)*")]
    private static partial Regex WordRegex();

    public static IEnumerable<string> SplitIntoWords(string text)
    {
        var regex = WordRegex();
        var matches = regex.Matches(text);
        return matches.Select(m => m.Value);
    }
}