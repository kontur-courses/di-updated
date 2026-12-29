using FluentAssertions;
using NUnit.Framework;
using WordCloudGenerator.Words;

namespace WordCloudGeneratorTests.Words
{
    [TestFixture]
    public class BoringWordsFilter_Should
    {
        private BoringWordsFilter filter;

        [SetUp]
        public void SetUp() =>
            filter = new BoringWordsFilter(["the", "and", "a"]);

        [TestCase("the")]
        [TestCase("and")]
        [TestCase("a")]
        public void ShouldKeep_BoringWord_ReturnsFalse(string word)
        {
            filter.ShouldKeep(word).Should().BeFalse();
        }

        [TestCase("кот")]
        [TestCase("word")]
        [TestCase("programming")]
        public void ShouldKeep_NormalWord_ReturnsTrue(string word)
        {
            filter.ShouldKeep(word).Should().BeTrue();
        }

        [Test]
        public void ShouldKeep_CaseInsensitive()
        {
            filter.ShouldKeep("THE").Should().BeFalse();
        }

        [Test]
        public void ShouldKeep_NullOrWhitespace_ReturnsFalse()
        {
            filter.ShouldKeep(null).Should().BeFalse();
            filter.ShouldKeep("   ").Should().BeFalse();
        }

        [Test]
        public void ShouldKeep_CustomStopWords_AreFiltered()
        {
            var filter = new BoringWordsFilter(new[] { "кот", "пес" });

            filter.ShouldKeep("кот").Should().BeFalse();
            filter.ShouldKeep("пес").Should().BeFalse();
            filter.ShouldKeep("собака").Should().BeTrue();
        }

        [Test]
        public void ShouldKeep_CustomStopWords_CaseInsensitive()
        {
            var filter = new BoringWordsFilter(["Кот"]);

            filter.ShouldKeep("кот").Should().BeFalse();
            filter.ShouldKeep("КОТ").Should().BeFalse();
        }
    }
}