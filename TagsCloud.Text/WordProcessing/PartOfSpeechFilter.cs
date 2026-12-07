using Catalyst;
using Mosaik.Core;

namespace TagsCloud.Text.WordProcessing;

public class PartOfSpeechFilter(
    Pipeline pipeline,
    HashSet<PartOfSpeech> partOfSpeeches,
    bool include = true,
    bool lemma = false)
    : IWordProcessingStep
{
    public IEnumerable<string> Process(IEnumerable<string> words)
    {
        foreach (var word in words)
        {
            var document = new Document(word, Language.Russian);
            pipeline.ProcessSingle(document);

            foreach (var span in document)
            {
                foreach (var token in span)
                {
                    var matches = partOfSpeeches.Contains(token.POS);
                    if (matches == include)
                        yield return lemma ? token.Lemma : token.Value;
                }
            }
        }
    }
}