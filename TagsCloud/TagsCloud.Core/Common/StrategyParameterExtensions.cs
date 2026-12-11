using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace TagsCloud.Core.Common;

public static class StrategyParameterExtensions
{
    public static T GetParameter<T>(
        this IReadOnlyDictionary<string, string> parameters,
        string key,
        T defaultValue)
        where T : IParsable<T>
    {
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        if (!TryGetValueIgnoreCase(parameters, key, out var rawValue))
            return defaultValue;

        if (!T.TryParse(rawValue, CultureInfo.InvariantCulture, out var parsed))
        {
            throw new ArgumentException(
                $"Parameter '{key}' has invalid value '{rawValue}' for {typeof(T).Name}.",
                nameof(parameters));
        }

        return parsed;
    }

    public static string? GetParameter(
        this IReadOnlyDictionary<string, string> parameters,
        string key,
        string? defaultValue = null)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        return TryGetValueIgnoreCase(parameters, key, out var rawValue)
            ? rawValue
            : defaultValue;
    }

    private static bool TryGetValueIgnoreCase(
        IReadOnlyDictionary<string, string> parameters,
        string key,
        [MaybeNullWhen(false)] out string value)
    {
        if (parameters.TryGetValue(key, out value))
            return true;

        foreach (var pair in parameters)
        {
            if (string.Equals(pair.Key, key, StringComparison.OrdinalIgnoreCase))
            {
                value = pair.Value;
                return true;
            }
        }

        value = null;
        return false;
    }
}
