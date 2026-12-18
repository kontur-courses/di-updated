using System.Text;
using FluentAssertions;
using TagsCloud.Core.Converters;

namespace TagsCloud.Tests.Converters;

[TestFixture]
public class TxtDocumentConverterTests
{
    private TxtDocumentConverter converter;

    [SetUp]
    public void SetUp()
    {
        converter = new();
    }

    [Test]
    public void SupportedExtensions_ShouldContainTxt()
    {
        converter.SupportedExtensions.Should().ContainSingle().Which.Should().Be(".txt");
    }

    [Test]
    public void Convert_ShouldReadAllLinesAndLeaveStreamOpen()
    {
        var content = "first\nsecond\r\nthird";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));

        var document = converter.Convert(stream);

        document.Lines.Should().Equal("first", "second", "third");
        stream.CanRead.Should().BeTrue();
    }

    [Test]
    public void Convert_ShouldHandleUtf8BomAndCyrillic()
    {
        var preamble = Encoding.UTF8.GetPreamble();
        var textBytes = Encoding.UTF8.GetBytes("Привет\nМир");
        var bytes = preamble.Concat(textBytes).ToArray();
        using var stream = new MemoryStream(bytes);

        var document = converter.Convert(stream);

        document.Lines.Should().Equal("Привет", "Мир");
    }

    [Test]
    public void Convert_ShouldReturnEmptyLines_WhenStreamIsEmpty()
    {
        using var stream = new MemoryStream();

        var document = converter.Convert(stream);

        document.Lines.Should().BeEmpty();
    }

    [Test]
    public void Convert_ShouldThrowArgumentNullException_WhenStreamIsNull()
    {
        var action = () => converter.Convert(null!);

        action.Should().Throw<ArgumentNullException>();
    }
}
