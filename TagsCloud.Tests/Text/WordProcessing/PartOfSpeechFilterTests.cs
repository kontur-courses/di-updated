using FluentAssertions;
using TagsCloud.Text.WordProcessing;
using FakeItEasy;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Tests.Text.WordProcessing;

[TestFixture]
public class PartOfSpeechFilterTests
{
    private IMorphAnalyzer _analyzer;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        _analyzer = A.Fake<IMorphAnalyzer>();
        A.CallTo(() => _analyzer.Analyze("бежать")).Returns(new WordInfo("бежать", PartOfSpeech.Verb));
        A.CallTo(() => _analyzer.Analyze("дом")).Returns(new WordInfo("дом", PartOfSpeech.Noun));
        A.CallTo(() => _analyzer.Analyze("я")).Returns(new WordInfo("я", PartOfSpeech.Pronoun));
    }

    [Test]
    public void Process_ReturnsOnlyAllowedPartOfSpeech()
    {
        var filter = new PartOfSpeechFilter(_analyzer, new HashSet<PartOfSpeech> { PartOfSpeech.Verb, PartOfSpeech.Pronoun });

        var result = filter.Process(["бежать", "дом", "я"]);

        result.Should().Equal("бежать", "я");
    }

    [Test]
    public void Process_CachesAnalysisResult_ForDuplicateWords()
    {
        var filter = new PartOfSpeechFilter(_analyzer, new HashSet<PartOfSpeech> { PartOfSpeech.Verb });

        var result = filter.Process(["бежать", "бежать", "дом", "дом"]);

        result.Should().Equal("бежать", "бежать");
        A.CallTo(() => _analyzer.Analyze("бежать")).MustHaveHappenedOnceExactly();
        A.CallTo(() => _analyzer.Analyze("дом")).MustHaveHappenedOnceExactly();
    }

    [Test]
    public void Process_EmptyAllowedPartsOfSpeech_ReturnEmpty()
    {
        var filter = new PartOfSpeechFilter(_analyzer,  new HashSet<PartOfSpeech>());

        var result = filter.Process(["бежать", "дом", "я" ]);

        result.Should().BeEmpty();
    }
}