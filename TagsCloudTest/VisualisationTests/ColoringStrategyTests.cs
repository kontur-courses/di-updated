using System.Drawing;
using FluentAssertions;
using TagsCloudVisualization.Visualisation.Strategy;

namespace TagsCloudTest.VisualisationTests
{
    [TestFixture]
    public class MonochromColoringStrategyTests
    {
        [TestCase("кот", 1, 10)]
        [TestCase("пёс", 10, 10)]
        [TestCase("дом", 5, 7)]
        public void GetColor_AlwaysReturnsConfiguredColor(string word, int frequency, int maxFrequency)
        {
            var strategy = new MonochromColoringStrategy(Color.Crimson);

            strategy.GetColor(word, frequency, maxFrequency).Should().Be(Color.Crimson);
        }
    }

    [TestFixture]
    public class RandomColoringStrategyTests
    {
        private static readonly Color[] Palette = { Color.Red, Color.Green, Color.Blue };

        [Test]
        public void GetColor_AlwaysReturnsColorFromPalette()
        {
            var strategy = new RandomColoringStrategy(Palette, new Random(1));

            var colors = Enumerable.Range(0, 200).Select(_ => strategy.GetColor("кот", 1, 1));

            colors.Should().OnlyContain(color => Palette.Contains(color));
        }

        [Test]
        public void GetColor_SingleColorPalette_AlwaysReturnsThatColor()
        {
            var strategy = new RandomColoringStrategy(new[] { Color.Gold }, new Random(1));

            var colors = Enumerable.Range(0, 20).Select(_ => strategy.GetColor("кот", 1, 1));

            colors.Should().OnlyContain(color => color == Color.Gold);
        }

        [Test]
        public void GetColor_SameSeed_GivesSameSequence()
        {
            var first = new RandomColoringStrategy(Palette, new Random(42));
            var second = new RandomColoringStrategy(Palette, new Random(42));

            var firstColors = Enumerable.Range(0, 30).Select(_ => first.GetColor("a", 1, 1));
            var secondColors = Enumerable.Range(0, 30).Select(_ => second.GetColor("a", 1, 1));

            firstColors.Should().Equal(secondColors);
        }

        [Test]
        public void GetColor_ManyCalls_UsesEveryColorOfPalette()
        {
            var strategy = new RandomColoringStrategy(Palette, new Random(7));

            var colors = Enumerable.Range(0, 200).Select(_ => strategy.GetColor("a", 1, 1));

            colors.Distinct().Should().BeEquivalentTo(Palette);
        }
    }
}
