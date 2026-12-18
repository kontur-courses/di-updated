namespace TagsCloudContainer.Core.Preprocessing.Transformers;

public class LowerCaseWordTransformer : IWordTransformer
{
    public string Transform(string word) => word.Trim().ToLowerInvariant();
}
