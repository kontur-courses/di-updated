namespace TagsCloud.Core.Common;

internal class StrategyRegistry<TStrategy> where TStrategy : class
{
    private readonly string strategyKind;
    private readonly Dictionary<string, TStrategy> strategies = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> Keys { get; }

    public StrategyRegistry(
        IEnumerable<TStrategy> items,
        Func<TStrategy, string> getKey,
        string strategyKind,
        Func<string, string>? normalizeKey = null)
        : this(items, item => [getKey(item)], strategyKind, normalizeKey)
    {
    }

    public StrategyRegistry(
        IEnumerable<TStrategy> items,
        Func<TStrategy, IEnumerable<string>> getKeys,
        string strategyKind,
        Func<string, string>? normalizeKey = null)
    {
        this.strategyKind = strategyKind;

        var normalizer = normalizeKey ?? (key => key.Trim());
        foreach (var item in items)
        {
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

        Keys = Array.AsReadOnly([.. strategies.Keys.OrderBy(key => key, StringComparer.OrdinalIgnoreCase)]);
    }

    public TStrategy Resolve(string key)
    {
        if (!strategies.TryGetValue(key, out var strategy))
        {
            var supported = string.Join(", ", Keys);
            throw new NotSupportedException(
                $"{strategyKind} '{key}' is not supported. Supported: {supported}.");
        }

        return strategy;
    }
}
