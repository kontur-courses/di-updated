using Pullenti.Morph;

namespace TagsCloud.Text.MorphAnalysis;

public class PullentiAnalyzer : IMorphAnalyzer
{
    static PullentiAnalyzer()
        => MorphologyService.Initialize(MorphLang.RU | MorphLang.EN);

    public WordInfo Analyze(string word)
    {
        var form = MorphologyService.Process(word)?
            .FirstOrDefault()?
            .WordForms?
            .FirstOrDefault();

        return form is null
            ? new WordInfo(word, PartOfSpeech.Undefined)
            : new WordInfo(form.NormalCase ?? word, ClassOf(form.Class));
    }

    private static PartOfSpeech ClassOf(MorphClass c) =>
        c.IsAdjective ? PartOfSpeech.Adjective
        : c.IsAdverb ? PartOfSpeech.Adverb
        : c.IsConjunction ? PartOfSpeech.Conjunction
        : c.IsNoun ? PartOfSpeech.Noun
        : c.IsPreposition ? PartOfSpeech.Preposition
        : c.IsPronoun ? PartOfSpeech.Pronoun
        : c.IsProper ? PartOfSpeech.Proper
        : c.IsVerb ? PartOfSpeech.Verb
        : PartOfSpeech.Undefined;
}