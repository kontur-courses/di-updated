namespace TagsCloudContainer.Core.Layout;

public sealed record LayoutSettings
{
    public const string DefaultAlgorithmName = CircularCloudLayouterFactory.Name;

    public static LayoutSettings Default { get; } =
        new(DefaultAlgorithmName, DefaultDistanceBetweenTurns, DefaultAngleStepRadians, DefaultRowWidth);

    public string AlgorithmName { get; }
    public double DistanceBetweenTurns { get; }
    public double AngleStepRadians { get; }
    public int RowWidth { get; }

    private const double DefaultDistanceBetweenTurns = 1;
    private const double DefaultAngleStepRadians = 0.1;
    private const int DefaultRowWidth = 600;

    public LayoutSettings(string algorithmName, double distanceBetweenTurns, double angleStepRadians, int rowWidth)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(algorithmName);
        if (!double.IsFinite(distanceBetweenTurns) || distanceBetweenTurns <= 0)
            throw new ArgumentOutOfRangeException(nameof(distanceBetweenTurns), distanceBetweenTurns,
                "Distance between turns must be positive finite number");
        if (!double.IsFinite(angleStepRadians) || angleStepRadians <= 0)
            throw new ArgumentOutOfRangeException(nameof(angleStepRadians), angleStepRadians,
                "Angle step must be positive finite number");
        
        if (rowWidth <= 0)
            throw new ArgumentOutOfRangeException(nameof(rowWidth), rowWidth, "Row width must be positive");

        AlgorithmName = algorithmName;
        DistanceBetweenTurns = distanceBetweenTurns;
        AngleStepRadians = angleStepRadians;
        RowWidth = rowWidth;
    }
}
