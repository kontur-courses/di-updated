using System.Collections.Concurrent;
using TagsCloudVisualization.WordWorker.Abstraction;
using WeCantSpell.Hunspell;

namespace TagsCloudVisualization.WordWorker.WordTransformers
{

    public sealed class BaseFormWordTransformer : IWordTransformer
    {
        private readonly WordList wordList;
        private readonly ConcurrentDictionary<string, string> baseForms = new();

        public BaseFormWordTransformer(WordList wordList) => this.wordList = wordList;

        // В тексте слова повторяются, поэтому результат запоминаем
        public string Transform(string word) => baseForms.GetOrAdd(word, FindBaseForm);

        private string FindBaseForm(string word)
        {
            var candidates = new[] { wordList.CheckDetails(word).Root, word };
            return candidates.FirstOrDefault(candidate => candidate.Length > 0) ?? word;
        }
    }
}
