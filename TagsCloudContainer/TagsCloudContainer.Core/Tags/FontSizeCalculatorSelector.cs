namespace TagsCloudContainer.Core.Tags;

public sealed class FontSizeCalculatorSelector
{
    private readonly IReadOnlyDictionary<string, IFontSizeCalculator> calculatorsByName;

    public FontSizeCalculatorSelector(IEnumerable<IFontSizeCalculator> calculators)
    {
        ArgumentNullException.ThrowIfNull(calculators);

        calculatorsByName = calculators.ToDictionary(calculator => calculator.ScaleName, StringComparer.OrdinalIgnoreCase);
    }

    public IFontSizeCalculator Select(string scaleName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scaleName);

        return calculatorsByName.GetValueOrDefault(scaleName)
            ?? throw new ArgumentException(
                $"Unknown font scale '{scaleName}' Available are: {string.Join(", ", calculatorsByName.Keys)}",
                nameof(scaleName));
    }
}
