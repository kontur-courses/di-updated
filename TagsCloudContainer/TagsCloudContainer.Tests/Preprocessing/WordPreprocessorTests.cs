using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Preprocessing;

namespace TagsCloudContainer.Tests.Preprocessing;

[TestFixture]
public class WordPreprocessorTests
{
    [Test]
    public void Preprocess_ShouldKeepOnlyWordsAllowedByAllFilters_Test()
    {
        var preprocessor = new WordPreprocessor([], [new EmptyWordFilter(), new BoringWordsFilter()]);

        preprocessor
            .Preprocess(["облако", "", "и", "тег"], PreprocessingSettings.Default)
            .Should()
            .Equal("облако", "тег");
    }

    [Test]
    public void Preprocess_ShouldNormalizeWordsBeforeFiltering_Test()
    {
        var preprocessor = new WordPreprocessor(
            [new TrimNormalizer(), new LowerCaseNormalizer()],
            [new EmptyWordFilter(), new BoringWordsFilter()]);

        preprocessor
            .Preprocess(["  И ", "   ", "Облако"], PreprocessingSettings.Default)
            .Should()
            .Equal("облако");
    }
}
