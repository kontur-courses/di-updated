using System.Text;
using FluentAssertions;
using TagsCloud.Text.WordReading;

namespace TagsCloud.Text.Tests.WordReading;

[TestFixture]
public class TxtWordReaderTests
{
    private string _path = null!;

    [SetUp]
    public void SetUp()
    {
        _path = Path.GetTempFileName();
    }

    [TearDown]
    public void TearDown()
    {
        if (File.Exists(_path))
        {
            File.Delete(_path);
        }
    }

    [TestCaseSource(nameof(ReadWordsCases))]
    public void TxtWordReader_ReadWords_SplitsTextIntoWords(string input, string[] expected)
    {
        File.WriteAllText(_path, input, Encoding.UTF8);

        var result = new TxtWordReader().ReadWords(_path);

        result.Should().Equal(expected);
    }

    private static IEnumerable<TestCaseData> ReadWordsCases()
    {
        yield return new TestCaseData("time\nwater\nword", new[] { "time", "water", "word" })
            .SetName("Words split by newline");

        yield return new TestCaseData("  time  \r\n\r\n  water  ", new[] { "time", "water" })
            .SetName("Spaces, empty lines and windows line endings");

        yield return new TestCaseData("\n\n", Array.Empty<string>())
            .SetName("Only empty lines");

        yield return new TestCaseData("Some, words.\none - two.", new[] { "Some", "words", "one", "two" })
            .SetName("Punctuation");

        yield return new TestCaseData("кто-то don't", new[] { "кто-то", "don't" })
            .SetName("Hyphen and apostrophe inside word");

        yield return new TestCaseData("time\ntime", new[] { "time", "time" })
            .SetName("Duplicates are kept");
    }
}