using FluentAssertions;
using TagsCloudVisualization.WordWorker;
using TagsCloudVisualization.WordWorker.Model;

namespace TagsCloudTest.WordWorkerTests
{
    [TestFixture]
    public class WordFrequencyCounterTests
    {
        private readonly WordFrequencyCounter counter = new();

        [Test]
        public void Count_EmptyInput_ReturnsEmptyResult()
        {
            counter.CountAndSorting(Array.Empty<string>()).Should().BeEmpty();
        }

        [Test]
        public void Count_RepeatedWords_AreGroupedIntoSingleEntry()
        {
            var result = counter.CountAndSorting(new[] { "кот", "пёс", "кот", "кот" });

            result.Should().BeEquivalentTo(new[]
            {
                new WordFrequency("кот", 3),
                new WordFrequency("пёс", 1)
            });
        }

        [Test]
        public void Count_ResultHasNoDuplicateWords()
        {
            var result = counter.CountAndSorting(new[] { "a", "b", "a", "c", "b", "a" });

            result.Select(f => f.Word).Should().OnlyHaveUniqueItems();
        }

        [Test]
        public void Count_ResultIsOrderedByFrequencyDescending()
        {
            var result = counter.CountAndSorting(new[] { "a", "b", "b", "c", "c", "c" });

            result.Select(f => f.Word).Should().Equal("c", "b", "a");
        }

        [Test]
        public void Count_EqualFrequencies_AreOrderedAlphabetically()
        {
            var result = counter.CountAndSorting(new[] { "в", "а", "б" });

            result.Select(f => f.Word).Should().Equal("а", "б", "в");
        }

        [Test]
        public void Count_WordsDifferingOnlyInCase_AreDifferentWords()
        {
            var result = counter.CountAndSorting(new[] { "Кот", "кот" });

            result.Should().HaveCount(2);
        }
    }
}
