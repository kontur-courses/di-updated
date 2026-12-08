using FluentAssertions;
using TagsCloud.Text.WordProcessing;

namespace TagsCloud.Text.Tests.WordProcessing;

[TestFixture]
public class LowerCaseStepTests
{
    [Test]
    public void Process_ShouldConvertWordsToLowerCase()
    {
        var normalizeCase = new LowerCaseStep();
        var words = new[] { "HELLO", "WORLD" };

        var result = normalizeCase.Process(words);

        result.Should().Equal("hello", "world");
    }
}