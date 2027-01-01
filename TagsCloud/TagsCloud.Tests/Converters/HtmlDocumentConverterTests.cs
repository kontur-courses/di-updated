using System.Text;
using FluentAssertions;
using TagsCloud.Core.Converters;

namespace TagsCloud.Tests.Converters;

[TestFixture]
public class HtmlDocumentConverterTests
{
    private HtmlDocumentConverter converter;

    [SetUp]
    public void SetUp()
    {
        converter = new();
    }

    [Test]
    public void SupportedExtensions_ShouldContainHtmlAndHtm()
    {
        converter.SupportedExtensions.Should().BeEquivalentTo(".html", ".htm");
    }

    [Test]
    public void Convert_ShouldExtractVisibleTextDecodeEntitiesAndIgnoreScriptsAndStyles()
    {
        const string html =
            """
            <!DOCTYPE html>
            <html>
              <head><title>Ignored Title</title><style>.hidden { color: red; }</style></head>
              <body>
                <!-- comment to ignore -->
                <h1>Architecture</h1>
                <p><strong>Dep</strong>endency &amp; Injection</p>
                <ul>
                  <li>Привет<br/>Мир</li>
                </ul>
                <script>console.log("ignored");</script>
              </body>
            </html>
            """;

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(html));

        var document = converter.Convert(stream);

        document.Lines.Should().Equal(
            "Architecture",
            "Dependency & Injection",
            "Привет",
            "Мир");
        stream.CanRead.Should().BeTrue();
    }

    [Test]
    public void Convert_ShouldHandleQuotedAnglesAndComparisonsInsideScripts()
    {
        const string html =
            """
            <div title="a > b">Visible</div>
            <script>if (x < y && y > 0) { alert("</scriptFake>"); }</script>
            <p>AfterScript</p>
            """;

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(html));

        var document = converter.Convert(stream);

        document.Lines.Should().Equal("Visible", "AfterScript");
    }

    [Test]
    public void Convert_ShouldNormalizeNbspAndPreserveUnclosedLessThanSign()
    {
        const string html = "<p>First&nbsp;Second</p><p>2 < 3</p>";

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(html));

        var document = converter.Convert(stream);

        document.Lines.Should().Equal("First Second", "2 < 3");
    }

    [Test]
    public void Convert_ShouldReturnEmptyLines_WhenHtmlHasNoVisibleText()
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes("<div>   <!-- empty --> </div>"));

        var document = converter.Convert(stream);

        document.Lines.Should().BeEmpty();
    }

    [Test]
    public void Convert_ShouldThrowArgumentNullException_WhenStreamIsNull()
    {
        var action = () => converter.Convert(null!);

        action.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Convert_ShouldIgnoreStyleAndNoscriptInsideBody()
    {
        const string html =
            """
        <body>
          <style>.inline { display: none; }</style>
          <noscript><p>Enable JS</p></noscript>
          <p>Visible</p>
        </body>
        """;

        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(html));

        var document = converter.Convert(stream);

        document.Lines.Should().Equal("Visible");
    }
}
