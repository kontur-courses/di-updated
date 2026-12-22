using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using WordCloudGenerator.Layout;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Words;

namespace WordCloudGeneratorTests.Layout
{
    [TestFixture]
    public class LinearWordSizeCalculator_Should
    {
        private LinearWordSizeCalculator calculator;
        private FontSettings font;

        [SetUp]
        public void SetUp()
        {
            calculator = new LinearWordSizeCalculator();
            font = new FontSettings
            {
                Family = "Arial",
                MinSize = 10,
                MaxSize = 40,
                DefaultColor = Color.Black,
            };
        }

        [Test]
        public void Calculate_MaxFrequencyWord_GetsMaxFontSize()
        {
            var word = new Word("кот", 10);

            var result = calculator.Calculate(word, maxFrequency: 10, font);

            result.FontSize.Should().BeApproximately(40f, 0.01f);
        }

        [Test]
        public void Calculate_MinFrequencyWord_GetsMinFontSize()
        {
            var word = new Word("мышь", 1);

            var result = calculator.Calculate(word, maxFrequency: 10, font);

            result.FontSize.Should().BeApproximately(10f, 0.01f);
        }

        [Test]
        public void Calculate_MoreFrequentWord_LargerSize()
        {
            var rare = calculator.Calculate(new Word("мышь", 1), 10, font);
            var frequent = calculator.Calculate(new Word("кот", 10), 10, font);

            frequent.FontSize.Should().BeGreaterThan(rare.FontSize);
            frequent.Size.Width.Should().BeGreaterThan(rare.Size.Width);
            frequent.Size.Height.Should().BeGreaterThan(rare.Size.Height);
        }

        [Test]
        public void Calculate_ReturnsPositiveSize()
        {
            var result = calculator.Calculate(new Word("кот", 5), 10, font);

            result.Size.Width.Should().BeGreaterThan(0);
            result.Size.Height.Should().BeGreaterThan(0);
        }

        [Test]
        public void Calculate_NullWord_Throws()
        {
            calculator.Invoking(c => c.Calculate(null, 10, font))
                .Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Calculate_NonPositiveMaxFrequency_Throws()
        {
            calculator.Invoking(c => c.Calculate(new Word("кот", 1), 0, font))
                .Should().Throw<ArgumentException>();
        }
    }
}