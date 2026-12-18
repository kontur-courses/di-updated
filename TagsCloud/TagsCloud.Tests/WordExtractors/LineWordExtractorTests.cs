using FluentAssertions;
using TagsCloud.Core.Models;
using TagsCloud.Core.WordExtractors;

namespace TagsCloud.Tests.WordExtractors;

[TestFixture]
public class LineWordExtractorTests
{
    private LineWordExtractor extractor;

    [SetUp]
    public void SetUp()
    {
        extractor = new();
    }

    [Test]
    public void Mode_ShouldBeLines()
    {
        extractor.Mode.Should().Be("lines");
    }

    [Test]
    public void Extract_ShouldTrimWhitespaceAroundLines()
    {
        var document = new Document(["  apple  ", "\tbanana", "cherry\t", "   "]);

        var words = extractor.Extract(document).ToList();

        words.Should().Equal("apple", "banana", "cherry", "");
    }

    [Test]
    public void Extract_ShouldReturnEmpty_WhenDocumentIsEmpty()
    {
        var document = new Document([]);

        var words = extractor.Extract(document);

        words.Should().BeEmpty();
    }

    [Test]
    public void Extract_ShouldThrowArgumentNullException_WhenDocumentIsNull()
    {
        var action = () => extractor.Extract(null!);

        action.Should().Throw<ArgumentNullException>();
    }
}
