namespace TagsCloudContainer.Application.Words;

public interface IWordNormalizer
{
    string Normalize(string word);
}