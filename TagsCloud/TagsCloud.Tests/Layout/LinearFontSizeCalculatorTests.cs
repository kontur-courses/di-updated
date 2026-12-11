using FluentAssertions;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;

namespace TagsCloud.Tests.Layout;

[TestFixture]
public class LinearFontSizeCalculatorTests
{
    private LinearFontSizeCalculator calculator;

    [SetUp]
    public void SetUp()
    {
        calculator = new();
    }

    [Test]
    public void Calculate_ShouldReturnEmpty_WhenWordsListIsEmpty()
    {
        var result = calculator.Calculate([], 12f, 48f);

        result.Should().BeEmpty();
    }

    [Test]
    public void Calculate_ShouldAssignAverageFontSize_WhenAllWordsHaveSameFrequency()
    {
        var words = new[]
        {
            new WordFrequency("alpha", 3),
            new WordFrequency("beta", 3)
        };

        var result = calculator.Calculate(words, 10f, 30f);

        result.Should().Equal(
            new WeightedWord("alpha", 3, 20f),
            new WeightedWord("beta", 3, 20f));
    }

    [Test]
    public void Calculate_ShouldScaleFontSizesLinearlyBetweenMinAndMax()
    {
        var words = new[]
        {
            new WordFrequency("frequent", 10),
            new WordFrequency("medium", 6),
            new WordFrequency("rare", 2)
        };

        var result = calculator.Calculate(words, 10f, 50f);

        result.Should().Equal(
            new WeightedWord("frequent", 10, 50f),
            new WeightedWord("medium", 6, 30f),
            new WeightedWord("rare", 2, 10f));
    }

    [TestCase(0f, 20f)]
    [TestCase(-5f, 20f)]
    [TestCase(30f, 20f)]
    public void Calculate_ShouldThrowArgumentOutOfRangeException_WhenFontBoundsAreInvalid(float min, float max)
    {
        var action = () => calculator.Calculate([new WordFrequency("word", 1)], min, max);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void Calculate_ShouldThrowArgumentNullException_WhenWordsIsNull()
    {
        var action = () => calculator.Calculate(null!, 10f, 20f);

        action.Should().Throw<ArgumentNullException>();
    }
}
