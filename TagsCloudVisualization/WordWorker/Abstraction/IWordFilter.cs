namespace TagsCloudVisualization.WordWorker.Abstraction;

public interface IWordFilter
{
    bool IsAllowed(string word);
}
