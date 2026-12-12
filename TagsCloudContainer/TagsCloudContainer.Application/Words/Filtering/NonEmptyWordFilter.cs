using TagsCloudContainer.Application.Words;

namespace TagsCloudContainer.Application.Words.Filtering;

public sealed class NonEmptyWordFilter : IWordFilter
{
    public bool IsAllowed(string word)
    {
        return !string.IsNullOrWhiteSpace(word);
    }
}