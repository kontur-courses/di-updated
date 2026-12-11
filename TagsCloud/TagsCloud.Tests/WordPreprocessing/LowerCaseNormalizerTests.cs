using FluentAssertions;
using TagsCloud.Core.Models;
using TagsCloud.Core.WordPreprocessing;

namespace TagsCloud.Tests.WordPreprocessing;

[TestFixture]
public class LowerCaseNormalizerTests
{
    private LowerCaseNormalizer normalizer;

    [SetUp]
    public void SetUp()
    {
        normalizer = new();
    }

    [TestCase("Hello", "hello")]
    [TestCase("WORLD", "world")]
    [TestCase("Привет", "привет")]
    [TestCase("АБВГД", "абвгд")]
    public void Normalize_ShouldConvertToLowerCaseAndPreservePartOfSpeech(string input, string expected)
    {
        var token = new WordToken(input, PartOfSpeech.Noun);

        var result = normalizer.Normalize(token);

        result.Value.Should().Be(expected);
        result.PartOfSpeech.Should().Be(PartOfSpeech.Noun);
    }

    [Test]
    public void Normalize_ShouldThrowArgumentNullException_WhenTokenIsNull()
    {
        var action = () => normalizer.Normalize(null!);

        action.Should().Throw<ArgumentNullException>();
    }
}
