namespace TagsCloudVisualization.Words.Interfaces;

public interface IWordFilter
{
    bool IsKeep(string word);
}