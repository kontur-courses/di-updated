namespace TagsCloudContainer.Application.Words;

public interface IWordFilter
{
    bool IsAllowed(string word);
}