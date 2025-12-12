namespace TagsCloudVisualization;

public class PointGeneratorFactory(SpiralPointGenerator spiral, SquarePointGenerator square) : IPointGeneratorFactory
{
    public IPointGenerator Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return spiral;

        return name.ToLowerInvariant() switch
        {
            "spiral" => spiral,
            "square" => square,
            _ => throw new ArgumentException($"Unknown generator: {name}")
        };
    }
}