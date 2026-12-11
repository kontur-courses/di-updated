namespace TagsCloudContainer.Core.Layout;

public sealed class CloudLayouterFactorySelector
{
    private readonly IReadOnlyDictionary<string, ICloudLayouterFactory> factoriesByName;

    public CloudLayouterFactorySelector(IEnumerable<ICloudLayouterFactory> factories)
    {
        ArgumentNullException.ThrowIfNull(factories);

        factoriesByName = factories.ToDictionary(factory => factory.AlgorithmName, StringComparer.OrdinalIgnoreCase);
    }

    public ICloudLayouterFactory Select(string algorithmName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(algorithmName);

        return factoriesByName.GetValueOrDefault(algorithmName)
            ?? throw new ArgumentException(
                $"Unknown layout algorithm '{algorithmName}'. Available: {string.Join(", ", factoriesByName.Keys)}",
                nameof(algorithmName));
    }
}
