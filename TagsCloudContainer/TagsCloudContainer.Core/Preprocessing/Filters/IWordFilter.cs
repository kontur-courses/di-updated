namespace TagsCloudContainer.Core.Preprocessing.Filters;

public interface IWordFilter
{
    bool ShouldInclude(string word);
}
