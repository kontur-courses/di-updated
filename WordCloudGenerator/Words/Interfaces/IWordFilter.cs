namespace WordCloudGenerator.Words.Interfaces
{
    public interface IWordFilter
    {
        bool ShouldKeep(string word);
    }
}