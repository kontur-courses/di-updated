using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Tokenization;

namespace TagsCloudContainer.Tests.Tokenization;

[TestFixture]
public class LineTextTokenizer_Tests
{
    private readonly LineTextTokenizer tokenizer = new();

    [Test]
    public void Tokenize_EmptyText_ReturnsEmptySequence()
    {
        tokenizer.Tokenize(string.Empty).Should().BeEmpty();
    }

    [Test]
    public void Tokenize_WordsPerLineWithDifferentLineEndingsAndSpaces_ReturnsTrimmedNonEmptyLines()
    {
        var text = "  Cloud \r\n\r\n  Тег  \n\tContainer\r\n   \n";

        var tokens = tokenizer.Tokenize(text).ToArray();

        tokens.Should().Equal("Cloud", "Тег", "Container");
    }
}
