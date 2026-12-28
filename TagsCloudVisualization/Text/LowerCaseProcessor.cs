using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization.Text;

/// <summary>
/// Приводит слова к нижнему регистру
/// </summary>
public sealed class LowerCaseProcessor : IWordProcessor
{
    /// <summary>
    /// Меняет регистр, чтобы при подсчёте «Облако» и «облако» считались одним словом
    /// </summary>
    public IEnumerable<string> Process(IEnumerable<string> words, CloudConfig config)
    {
        return words.Select(word => word.ToLowerInvariant());
    }
}