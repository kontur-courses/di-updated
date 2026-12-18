using DeepMorphy;
using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure.WordTransformers;

public class NounFilter(MorphAnalyzer analyzer) : IWordFilter
{
    public bool IsAllowed(string word)
    {
        var result = analyzer.Parse([word]).First();

        return result.BestTag["чр"] == "сущ";
    }
}