using TagsCloud.Text.MorphAnalysis;
using FluentAssertions;

namespace TagsCloud.Text.Tests.MorphAnalysis;

[TestFixture]
public class PullentiAnalyzerTests
{
    private PullentiAnalyzer _analyzer;

    [OneTimeSetUp]
    public void SetUp()
    {
        _analyzer = new PullentiAnalyzer();
    }

    [TestCase("красивый", WordClass.Adjective)]
    [TestCase("вчера", WordClass.Adverb)]
    [TestCase("и", WordClass.Conjunction)]
    [TestCase("бег", WordClass.Noun)]
    [TestCase("над", WordClass.Preposition)]
    [TestCase("он", WordClass.Pronoun)]
    [TestCase("бегать", WordClass.Verb)]
    [TestCase("зачем", WordClass.Undefined)]
    [TestCase("", WordClass.Undefined)]
    public void Analyze_ShouldReturnCorrectWordClass(string word, WordClass expectedClass)
    {
        var result = _analyzer.Analyze(word);

        result.Class.Should().Be(expectedClass);
    }

    [TestCase("красивый", "красивый")]
    [TestCase("красивая", "красивая")]
    [TestCase("кота", "кот")]
    [TestCase("коту", "кот")]
    [TestCase("котом", "кот")]
    [TestCase("тетрадью", "тетрадь")]
    [TestCase("бегут", "бежать")]
    [TestCase("читала", "читать")]
    public void Analyze_ShouldReturnCorrectLemma(string word, string expectedLemma)
    {
        var result = _analyzer.Analyze(word);

        result.Lemma.Should().BeEquivalentTo(expectedLemma);
    }
}
