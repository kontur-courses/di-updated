namespace TagsCloudContainer.Core.Rendering;

public sealed class ColorSchemeSelector
{
    private readonly IReadOnlyDictionary<string, IColorScheme> schemesByName;

    public ColorSchemeSelector(IEnumerable<IColorScheme> schemes)
    {
        ArgumentNullException.ThrowIfNull(schemes);

        schemesByName = schemes.ToDictionary(scheme => scheme.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IColorScheme Select(string schemeName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schemeName);

        return schemesByName.GetValueOrDefault(schemeName)
            ?? throw new ArgumentException(
                $"Unknown color scheme '{schemeName}'. Available: {string.Join(", ", schemesByName.Keys)}",
                nameof(schemeName));
    }
}
