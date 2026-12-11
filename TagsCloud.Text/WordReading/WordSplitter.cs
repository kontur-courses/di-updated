using System.Text.RegularExpressions;

namespace TagsCloud.Text.WordReading;

internal static partial class WordSplitter
{
    [GeneratedRegex(@"\p{L}+(?:[-']\p{L}+)*")]
    private static partial Regex WordRegex();

    public static IEnumerable<string> SplitIntoWords(string text)
        => WordRegex().Matches(text).Select(match => match.Value);
}