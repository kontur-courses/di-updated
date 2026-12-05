namespace TagsCloudContainer.Core.Generation;

public interface ITagCloudGenerator
{
    void Generate(TagCloudRequest request);
}
