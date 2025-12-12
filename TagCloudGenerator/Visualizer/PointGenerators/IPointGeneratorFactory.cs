namespace TagsCloudVisualization;

public interface IPointGeneratorFactory
{
    IPointGenerator Create(string name);
}