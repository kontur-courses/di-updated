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
            ? new WordInfo(word, WordClass.Undefined)
            : new WordInfo(form.NormalCase ?? word, ClassOf(form.Class));
    }

    private static WordClass ClassOf(MorphClass c) =>
        c.IsAdjective ? WordClass.Adjective
        : c.IsAdverb ? WordClass.Adverb
        : c.IsConjunction ? WordClass.Conjunction
        : c.IsNoun ? WordClass.Noun
        : c.IsPreposition ? WordClass.Preposition
        : c.IsPronoun ? WordClass.Pronoun
        : c.IsProper ? WordClass.Proper
        : c.IsVerb ? WordClass.Verb
        : WordClass.Undefined;
}