using FluentAssertions;
using TagsCloudVisualization.WordWorker;
using TagsCloudVisualization.WordWorker.Tokenizers;
using TagsCloudVisualization.WordWorker.WordTransformers;

namespace TagsCloudTest.WordWorkerTests
{
    [TestFixture]
    public class OneLineOneWordTokenizerTests
    {
        private readonly OneLineOneWordTokenizer tokenizer = new();

        [TestCase("кот\r\nпёс\r\nдом")]
        [TestCase("кот\nпёс\nдом")]
        [TestCase("кот\rпёс\rдом")]
        public void Tokenize_SplitsTextByLineBreaks(string text)
        {
            tokenizer.Tokenize(text).Should().Equal("кот", "пёс", "дом");
        }

        [Test]
        public void Tokenize_SkipsEmptyLines()
        {
            tokenizer.Tokenize("кот\n\n\nпёс\n").Should().Equal("кот", "пёс");
        }

        [Test]
        public void Tokenize_EmptyText_ReturnsNoWords()
        {
            tokenizer.Tokenize("").Should().BeEmpty();
        }

        [Test]
        public void Tokenize_KeepsRepeatedWords()
        {
            tokenizer.Tokenize("кот\nкот").Should().Equal("кот", "кот");
        }
    }

    [TestFixture]
    public class ToLowerWordTransformerTests
    {
        private readonly ToLowerWordTransformer transformer = new();

        [TestCase("КОТ", "кот")]
        [TestCase("Кот", "кот")]
        [TestCase("кот", "кот")]
        [TestCase("Hello", "hello")]
        public void Transform_ReturnsWordInLowerCase(string word, string expected)
        {
            transformer.Transform(word).Should().Be(expected);
        }
    }
}
