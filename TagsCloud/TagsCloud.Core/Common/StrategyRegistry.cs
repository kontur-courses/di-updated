namespace TagsCloud.Core.Common;

internal class StrategyRegistry<TStrategy>(
    IEnumerable<TStrategy> items,
    Func<TStrategy, IEnumerable<string>> getKeys,
    string strategyKind,
    Func<string, string>? normalizeKey = null)
    where TStrategy : class
{
    private readonly string strategyKind = ValidateKind(strategyKind);
    private readonly StrategyState state =
        CreateState(items, getKeys, strategyKind, normalizeKey);

    public IReadOnlyCollection<string> Keys => state.Keys;

    public StrategyRegistry(
        IEnumerable<TStrategy> items,
        Func<TStrategy, string> getKey,
        string strategyKind,
        Func<string, string>? normalizeKey = null)
        : this(
            items,
            item =>
            {
                ArgumentNullException.ThrowIfNull(item);
                return [getKey(item)];
            },
            strategyKind,
            normalizeKey)
    {
    }

    public TStrategy Resolve(string key)
    {
        ArgumentNullException.ThrowIfNull(key);

        if (!state.Strategies.TryGetValue(key, out var strategy))
        {
            var supported = string.Join(", ", Keys);
            throw new NotSupportedException(
                $"{strategyKind} '{key}' is not supported. Supported: {supported}.");
        }

        return strategy;
    }

    private static string ValidateKind(string strategyKind)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(strategyKind);
        return strategyKind;
    }

    private static StrategyState CreateState(
        IEnumerable<TStrategy> items,
        Func<TStrategy, IEnumerable<string>> getKeys,
        string strategyKind,
        Func<string, string>? normalizeKey)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(getKeys);
        ArgumentException.ThrowIfNullOrWhiteSpace(strategyKind);

        var normalizer = normalizeKey ?? (key => key.Trim());
        var strategies = new Dictionary<string, TStrategy>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            ArgumentNullException.ThrowIfNull(item);

            foreach (var rawKey in getKeys(item))
            {
                var normalized = normalizer(rawKey);
                ArgumentException.ThrowIfNullOrWhiteSpace(normalized);

                if (!strategies.TryAdd(normalized, item))
                {
                    throw new ArgumentException(
                        $"Duplicate {strategyKind} registration for '{normalized}'.",
                        nameof(items));
                }
            }
        }

        var keys = Array.AsReadOnly([.. strategies.Keys.OrderBy(key => key, StringComparer.OrdinalIgnoreCase)]);
        return new StrategyState(strategies, keys);
    }

    private sealed record StrategyState(
        Dictionary<string, TStrategy> Strategies,
        IReadOnlyCollection<string> Keys);
}
