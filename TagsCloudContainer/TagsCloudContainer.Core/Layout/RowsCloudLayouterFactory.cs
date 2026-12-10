namespace TagsCloudContainer.Core.Layout;

public sealed class RowsCloudLayouterFactory : ICloudLayouterFactory
{
    public const string Name = "rows";

    public string AlgorithmName => Name;

    public ICloudLayouter Create(LayoutSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new RowsCloudLayouter(settings.RowWidth);
    }
}
