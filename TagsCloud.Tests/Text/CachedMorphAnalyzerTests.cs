using FakeItEasy;
using FluentAssertions;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.Tests.Text;

[TestFixture]
public class CachedMorphAnalyzerTests
{
    private CachedMorphAnalyzer _cachedAnalyzer;
    private IMorphAnalyzer _analyzer;

    [OneTimeSetUp]
    public void SetUp()
    {
        _analyzer = A.Fake<IMorphAnalyzer>();
        A.CallTo(() => _analyzer.Analyze("бежать")).Returns(new WordInfo("бежать", PartOfSpeech.Verb));
        A.CallTo(() => _analyzer.Analyze("дом")).Returns(new WordInfo("дом", PartOfSpeech.Noun));
        _cachedAnalyzer = new CachedMorphAnalyzer(_analyzer);
    }

    [Test]
    public void Process_CachesAnalysisResult_ForDuplicateWords()
    {
        var result1 = _cachedAnalyzer.Analyze("бежать");
        var result2 = _cachedAnalyzer.Analyze("бежать");

        A.CallTo(() => _analyzer.Analyze("бежать")).MustHaveHappenedOnceExactly();
        result1.Should().BeEquivalentTo(result2);
    }
}