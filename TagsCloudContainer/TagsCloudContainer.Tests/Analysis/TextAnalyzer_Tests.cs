using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Analysis;
using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Preprocessing.Filters;
using TagsCloudContainer.Core.Preprocessing.Transformers;
using TagsCloudContainer.Core.Reading;
using TagsCloudContainer.Core.Tokenization;

namespace TagsCloudContainer.Tests.Analysis;

[TestFixture]
public class TextAnalyzer_Tests
{
    private string tempDirectory = null!;
    private TextAnalyzer textAnalyzer = null!;

    [SetUp]
    public void SetUp()
    {
        tempDirectory = Path.Combine(Path.GetTempPath(), $"TagsCloudAnalyzerTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDirectory);

        textAnalyzer = new TextAnalyzer(
            new TextReaderProvider([new TxtTextReader()]),
            new LineTextTokenizer(),
            new WordPreprocessor(
                [new LowerCaseWordTransformer()],
                [new BoringWordsFilter([new DefaultBoringWordsProvider()])]),
            new WordCounter());
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(tempDirectory))
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Test]
    public void AnalyzeFile_TxtWithMixedCaseBoringWordsAndDuplicates_ProducesNormalizedFrequencies()
    {
        var filePath = Path.Combine(tempDirectory, "sample.txt");
        File.WriteAllLines(filePath, [
            "Облако",
            "и",
            "  облако ",
            "ТЕГ",
            "для",
            "",
            "ОБЛАКО",
            "на",
            "Тег",
            "Код"
        ]);

        var result = textAnalyzer.AnalyzeFile(filePath);

        result.Should().Equal(
            new WeightedWord("облако", 3),
            new WeightedWord("тег", 2),
            new WeightedWord("код", 1));
    }
}
