using FluentAssertions;
using TagsCloud.Text.MorphAnalysis;
using TagsCloud.Text.WordProcessing;

namespace TagsCloud.Tests.Text;

public class WordFrequencyIntegrationTests
{
    [Test]
    public void Count_WithNounFilter_GroupsNounFormsByLemma()
    {
        var analyzer = new PullentiAnalyzer();
        var processor = new WordProcessor([
            new PartOfSpeechFilter(analyzer, new HashSet<PartOfSpeech> { PartOfSpeech.Noun }),
            new LemmaStep(analyzer),
            new LowerCaseStep()
        ]);
        var counter = new WordFrequencyCounter();

        var words = processor.Process(["Кот", "и", "кота", "над", "котом", "тетрадью"]);

        counter.Count(words).Should().Equal(new WordFrequency("кот", 3), new WordFrequency("тетрадь", 1));
    }
}
