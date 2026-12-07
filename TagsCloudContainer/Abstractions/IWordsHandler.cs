namespace TagsCloudContainer.Abstractions;

public interface IWordsHandler
{
    public Dictionary<string, int> HandleWordsToDictionary(string[] words);
}
