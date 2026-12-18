using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure.WordTransformers;

/// <summary>
/// Приводит слово к нижнему регистру
/// </summary>
public class LowerCaseTransformer : IWordTransformer
{
    public string Transform(string word)
    {
        return word.ToLowerInvariant();
    }
}