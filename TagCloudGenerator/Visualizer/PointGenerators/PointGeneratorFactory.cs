namespace TagsCloudVisualization;

public class PointGeneratorFactory : IPointGeneratorFactory
{
    private readonly IReadOnlyDictionary<string, IPointGenerator> generators;
    private readonly IPointGenerator defaultGenerator;

    public PointGeneratorFactory(SpiralPointGenerator spiral, SquarePointGenerator square)
    {
        defaultGenerator = spiral;
        generators = new Dictionary<string, IPointGenerator>(StringComparer.OrdinalIgnoreCase)
        {
            [NormalizeKey(spiral.GetType().Name)] = spiral,
            [NormalizeKey(square.GetType().Name)] = square,
        };
    }

    public IPointGenerator Create(string name)
    {
        var key = NormalizeKey(name);
        generators.TryGetValue(key, out var generator);
        return generator ?? defaultGenerator;
    }

    private static string NormalizeKey(string? name)
        => (name ?? string.Empty).Trim().ToLowerInvariant().Replace("pointgenerator", "");
}