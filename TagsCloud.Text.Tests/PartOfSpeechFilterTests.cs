using Catalyst;
using Catalyst.Models;
using FluentAssertions;
using Mosaik.Core;
using TagsCloud.Text.WordProcessing;

namespace TagsCloud.Text.Tests;

[TestFixture]
public class PartOfSpeechFilterTests
{
    private Pipeline pipeline = null!;

    [OneTimeSetUp]
    public async Task LoadRussianPipeline()
    {
        Russian.Register();
        Storage.Current = new DiskStorage(
            Path.Combine(TestContext.CurrentContext.WorkDirectory, "catalyst-models"));

        pipeline = await Pipeline.ForAsync(Language.Russian);
    }

    [TestCaseSource(nameof(FilterPosTestCases))]
    public void Process_FiltersPosAccordingToInclude(
        HashSet<PartOfSpeech> partOfSpeeches,
        bool include,
        string[] input,
        string[] expected)
    {
        var filter = new PartOfSpeechFilter(pipeline, partOfSpeeches, include);

        var result = filter.Process(input).ToArray();

        result.Should().Equal(expected);
    }

    [Ignore("Текущая русская модель Catalyst возвращает исходную форму слова")]
    [TestCaseSource(nameof(FilterLemmaTestCases))]
    public void Process_FiltersLemmaAccordingToInclude(
        bool lemma,
        string[] input,
        string[] expected)
    {
        var filter = new PartOfSpeechFilter(pipeline, [], include: false, lemma);

        var result = filter.Process(input).ToArray();

        result.Should().Equal(expected);
    }


    private static IEnumerable<TestCaseData> FilterLemmaTestCases()
    {
        yield return new TestCaseData(
            true,
            new[] { "кот", "кота", "коту", "котом", "коте" },
            new[] { "кот", "кот", "кот", "кот", "кот" });

        yield return new TestCaseData(
            false,
            new[] { "кот", "кота", "коту", "котом", "коте" },
            new[] { "кот", "кота", "коту", "котом", "коте" });
    }

    private static IEnumerable<TestCaseData> FilterPosTestCases()
    {
        yield return new TestCaseData(
            new HashSet<PartOfSpeech> { PartOfSpeech.NOUN },
            true,
            new[] { "кошка", "дом", "читать", "я" },
            new[] { "кошка", "дом" });

        yield return new TestCaseData(
            new HashSet<PartOfSpeech> { PartOfSpeech.NOUN },
            false,
            new[] { "кошка", "дом", "читать", "я" },
            new[] { "читать", "я" });

        yield return new TestCaseData(
            new HashSet<PartOfSpeech> { PartOfSpeech.NOUN, PartOfSpeech.PRON },
            true,
            new[] { "кошка", "дом", "читать", "я" },
            new[] { "кошка", "дом", "я" });
    }

}