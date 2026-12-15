using FluentAssertions;
using TagsCloudVisualization.Visualisation;

namespace TagsCloudTest.VisualisationTests
{
    [TestFixture]
    public class LinearFontSizeCalculatorTests
    {
        private readonly LinearFontSizeCalculator calculator =
            new(TestSettings.Create(minFontSize: 10, maxFontSize: 50));

        [Test]
        public void Calculate_MostFrequentWord_GetsMaxFontSize()
        {
            calculator.Calculate(frequency: 10, maxFrequency: 10).Should().BeApproximately(50, 0.001f);
        }

        [Test]
        public void Calculate_SingleWord_GetsMaxFontSize()
        {
            calculator.Calculate(frequency: 1, maxFrequency: 1).Should().BeApproximately(50, 0.001f);
        }

        [Test]
        public void Calculate_HalfOfMaxFrequency_GetsMiddleFontSize()
        {
            calculator.Calculate(frequency: 5, maxFrequency: 10).Should().BeApproximately(30, 0.001f);
        }

        [Test]
        public void Calculate_MoreFrequentWord_GetsLargerFont()
        {
            var rare = calculator.Calculate(2, 10);
            var frequent = calculator.Calculate(7, 10);

            frequent.Should().BeGreaterThan(rare);
        }

        [TestCase(1, 10)]
        [TestCase(5, 10)]
        [TestCase(10, 10)]
        [TestCase(3, 3)]
        public void Calculate_AnyFrequency_StaysWithinConfiguredRange(int frequency, int maxFrequency)
        {
            calculator.Calculate(frequency, maxFrequency).Should().BeInRange(10, 50);
        }
    }
}
