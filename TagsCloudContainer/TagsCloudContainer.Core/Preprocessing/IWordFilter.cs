namespace TagsCloudContainer.Core.Preprocessing;

public interface IWordFilter
{
    bool IsAllowed(string word, PreprocessingSettings settings);
}
