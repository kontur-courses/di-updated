using FluentAssertions;
using TagsCloudVisualization.WordWorker;
using TagsCloudVisualization.WordWorker.Abstraction;

namespace TagsCloudTest.WordWorkerTests
{
    [TestFixture]
    public class WordFilterTests
    {
        private StopWordFilter filter = null!;

        [SetUp]
        public void CreateFilter() => filter = new StopWordFilter();

        [Test]
        public void IsAllowed_NoStopWords_AllowsAnyWord()
        {
            filter.IsAllowed("кот").Should().BeTrue();
        }

        [Test]
        public void IsAllowed_StopWord_IsNotAllowed()
        {
            filter.AddStopWord("и");

            filter.IsAllowed("и").Should().BeFalse();
        }

        [Test]
        public void IsAllowed_OtherWordThanStopWord_IsAllowed()
        {
            filter.AddStopWord("и");

            filter.IsAllowed("кот").Should().BeTrue();
        }

        [Test]
        public void AddStopWord_NewWord_ReturnsTrue()
        {
            filter.AddStopWord("и").Should().BeTrue();
        }

        [Test]
        public void AddStopWord_ExistingWord_ReturnsFalse()
        {
            filter.AddStopWord("и");

            filter.AddStopWord("и").Should().BeFalse();
        }

        [Test]
        public void RemoveStopWord_ExistingWord_ReturnsTrueAndAllowsWord()
        {
            filter.AddStopWord("и");

            filter.RemoveStopWord("и").Should().BeTrue();
            filter.IsAllowed("и").Should().BeTrue();
        }

        [Test]
        public void RemoveStopWord_UnknownWord_ReturnsFalse()
        {
            filter.RemoveStopWord("и").Should().BeFalse();
        }

        [Test]
        public void TakeStopWordsFromFile_LoadsWordsTrimmedAndSkipsEmptyLines()
        {
            var reader = new StubFileReader("и \r\n\r\n  в\nна\n");

            filter.TakeStopWordsFromFile("any.txt", reader);

            filter.IsAllowed("и").Should().BeFalse();
            filter.IsAllowed("в").Should().BeFalse();
            filter.IsAllowed("на").Should().BeFalse();
            filter.IsAllowed("").Should().BeTrue();
        }

        [Test]
        public void TakeStopWordsFromFile_ReadsFromRequestedPath()
        {
            var reader = new StubFileReader("и");

            filter.TakeStopWordsFromFile("stop.txt", reader);

            reader.RequestedPath.Should().Be("stop.txt");
        }

        private sealed class StubFileReader : IFileReader
        {
            private readonly string content;

            public StubFileReader(string content) => this.content = content;

            public string? RequestedPath { get; private set; }

            public string Read(string filePath)
            {
                RequestedPath = filePath;
                return content;
            }
        }
    }
}
