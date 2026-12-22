using FluentAssertions;
using NUnit.Framework;
using WordCloudGenerator.Words;

namespace WordCloudGeneratorTests.Words
{
    [TestFixture]
    public class WordFrequencyCounter_Should
    {
        private WordFrequencyCounter counter;

        [SetUp]
        public void SetUp() => counter = new WordFrequencyCounter();

        [Test]
        public void Count_GroupsAndCounts()
        {
            var words = new[] { "кот", "кот", "собака", "кот", "собака", "мышь" };

            var result = counter.Count(words);

            result.Should().HaveCount(3);
            result.Should().Contain(w => w.Text == "кот" && w.Frequency == 3);
            result.Should().Contain(w => w.Text == "собака" && w.Frequency == 2);
            result.Should().Contain(w => w.Text == "мышь" && w.Frequency == 1);
        }

        [Test]
        public void Count_OrdersByFrequencyDescending()
        {
            var words = new[] { "мышь", "собака", "собака", "кот", "кот", "кот" };

            var result = counter.Count(words);

            result.Select(w => w.Text).Should().ContainInOrder("кот", "собака", "мышь");
        }

        [Test]
        public void Count_IgnoresEmptyAndWhitespace()
        {
            var words = new[] { "кот", "", "  ", null, "кот" };

            var result = counter.Count(words);

            result.Should().ContainSingle(w => w.Text == "кот" && w.Frequency == 2);
        }

        [Test]
        public void Count_EmptyInput_ReturnsEmpty()
        {
            counter.Count(Array.Empty<string>()).Should().BeEmpty();
        }

        [Test]
        public void Count_NullInput_Throws()
        {
            counter.Invoking(c => c.Count(null))
                .Should().Throw<ArgumentNullException>();
        }
    }
}