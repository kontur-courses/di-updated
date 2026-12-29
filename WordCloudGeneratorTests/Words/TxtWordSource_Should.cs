using System.IO;
using FluentAssertions;
using NUnit.Framework;
using WordCloudGenerator.Words;

namespace WordCloudGeneratorTests.Words
{
    [TestFixture]
    public class TxtWordSource_Should
    {
        private TxtWordSource source;
        private string tempFile;

        [SetUp]
        public void SetUp()
        {
            source = new TxtWordSource();
            tempFile = Path.Combine(Path.GetTempPath(), $"src-{System.Guid.NewGuid():N}.txt");
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(tempFile)) File.Delete(tempFile);
        }

        [TestCase(".txt")]
        [TestCase(".TXT")]
        [TestCase(".Txt")]
        public void CanHandle_TxtExtension_ReturnsTrue(string ext)
        {
            source.CanHandle(ext).Should().BeTrue();
        }

        [TestCase(".doc")]
        [TestCase(".docx")]
        [TestCase(".csv")]
        [TestCase("")]
        public void CanHandle_OtherExtensions_ReturnsFalse(string ext)
        {
            source.CanHandle(ext).Should().BeFalse();
        }

        [Test]
        public void ReadWords_ReadsWordsFromFile()
        {
            File.WriteAllLines(tempFile, ["кот", "собака", "мышь"]);

            var words = source.ReadWords(tempFile).ToList();

            words.Should().Equal("кот", "собака", "мышь");
        }

        [Test]
        public void ReadWords_MissingFile_Throws()
        {
            source.Invoking(s => s.ReadWords("/no/such/file.txt").ToList())
                .Should().Throw<FileNotFoundException>();
        }
    }
}