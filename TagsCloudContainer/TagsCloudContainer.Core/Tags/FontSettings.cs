namespace TagsCloudContainer.Core.Tags;

public sealed record FontSettings
{
    public static FontSettings Default { get; } = new(DefaultFamilyName, DefaultMinSize, DefaultMaxSize);

    public string FamilyName { get; }
    public float MinSize { get; }
    public float MaxSize { get; }

    private const string DefaultFamilyName = "Arial";
    private const float DefaultMinSize = 12;
    private const float DefaultMaxSize = 72;

    public FontSettings(string familyName, float minSize, float maxSize)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(familyName);
        if (!float.IsFinite(minSize) || minSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(minSize), minSize,
                "Min font size must be positive finite number");
        if (!float.IsFinite(maxSize) || maxSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxSize), maxSize,
                "Max font size must be positive finite number");
        ArgumentOutOfRangeException.ThrowIfLessThan(maxSize, minSize);

        FamilyName = familyName;
        MinSize = minSize;
        MaxSize = maxSize;
    }
}
