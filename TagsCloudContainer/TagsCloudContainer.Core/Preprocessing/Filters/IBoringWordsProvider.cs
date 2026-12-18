namespace TagsCloudContainer.Core.Preprocessing.Filters;

public interface IBoringWordsProvider
{
    IReadOnlySet<string> GetBoringWords();
}
