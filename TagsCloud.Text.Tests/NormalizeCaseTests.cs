using TagsCloud.Text.WordProcessing;
using FluentAssertions;

namespace TagsCloud.Text.Tests;

[TestFixture]
public class NormalizeCaseTests
{
    [Test]
    public void Process_WhenToLowerCase_IsTrue_ShouldConvertWordsToLowerCase()
    {
        var normalizeCase = new NormalizeCase(toLower: true);
        var words = new[] { "HELLO", "WORLD" };

        var result = normalizeCase.Process(words).ToArray();

        result.Should().Equal("hello", "world");
    }

    [Test]
    public void Process_WhenToLowerCase_IsFalse_ShouldConvertWordsToUpperCase()
    {
        var normalizeCase = new NormalizeCase(toLower: false);
        var words = new[] { "hello", "world" };

        var result = normalizeCase.Process(words).ToArray();

        result.Should().Equal("HELLO", "WORLD");
    }
}