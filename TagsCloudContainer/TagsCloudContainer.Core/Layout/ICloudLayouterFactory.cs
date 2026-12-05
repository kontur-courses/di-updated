namespace TagsCloudContainer.Core.Layout;

public interface ICloudLayouterFactory
{
    string AlgorithmName { get; }

    ICloudLayouter Create(LayoutSettings settings);
}
