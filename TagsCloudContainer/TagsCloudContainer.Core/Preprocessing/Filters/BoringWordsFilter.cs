namespace TagsCloudContainer.Core.Preprocessing.Filters;

public class BoringWordsFilter : IWordFilter
{
    private readonly HashSet<string> boringWords;

    public BoringWordsFilter(IEnumerable<IBoringWordsProvider> providers)
    {
        boringWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var provider in providers)
        {
            boringWords.UnionWith(provider.GetBoringWords());
        }
    }

    public bool ShouldInclude(string word) => !boringWords.Contains(word);
}
