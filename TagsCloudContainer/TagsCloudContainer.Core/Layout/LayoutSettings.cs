namespace TagsCloudContainer.Core.Layout;

public sealed record LayoutSettings
{
    public const string DefaultAlgorithmName = CircularCloudLayouterFactory.Name;

    public static LayoutSettings Default { get; } =
        new(DefaultAlgorithmName, DefaultDistanceBetweenTurns, DefaultAngleStepRadians);

    public string AlgorithmName { get; }
    public double DistanceBetweenTurns { get; }
    public double AngleStepRadians { get; }

    private const double DefaultDistanceBetweenTurns = 1;
    private const double DefaultAngleStepRadians = 0.1;

    public LayoutSettings(string algorithmName, double distanceBetweenTurns, double angleStepRadians)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(algorithmName);
        if (!double.IsFinite(distanceBetweenTurns) || distanceBetweenTurns <= 0)
            throw new ArgumentOutOfRangeException(nameof(distanceBetweenTurns), distanceBetweenTurns,
                "Distance between turns must be positive finite number");
        if (!double.IsFinite(angleStepRadians) || angleStepRadians <= 0)
            throw new ArgumentOutOfRangeException(nameof(angleStepRadians), angleStepRadians,
                "Angle step must be positive finite number");

        AlgorithmName = algorithmName;
        DistanceBetweenTurns = distanceBetweenTurns;
        AngleStepRadians = angleStepRadians;
    }
}
