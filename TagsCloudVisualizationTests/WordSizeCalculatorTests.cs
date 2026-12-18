using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class WordSizeCalculatorTests
{
    private readonly WordSizeCalculator calculator = new();

    [Test]
    public void Calculate_EmptyInput_ReturnsEmpty()
    {
        calculator.Calculate([], "Arial", 16, 64).Should().BeEmpty();
    }

    [Test]
    public void Calculate_MostFrequent_GetsMaxFontSize()
    {
        var words = new[]
        {
            new WordFrequency("кот", 10),
            new WordFrequency("пёс", 5),
            new WordFrequency("дом", 1),
        };

        var result = calculator.Calculate(words, "Arial", 16, 64);

        result.Should().Contain(w => w.Text == "кот" && w.FontSize == 64);
    }

    [Test]
    public void Calculate_LeastFrequent_GetsMinFontSize()
    {
        var words = new[]
        {
            new WordFrequency("кот", 10),
            new WordFrequency("пёс", 5),
            new WordFrequency("дом", 1),
        };

        var result = calculator.Calculate(words, "Arial", 16, 64);

        result.Should().Contain(w => w.Text == "дом" && w.FontSize == 16);
    }

    [Test]
    public void Calculate_Result_SortedByFontSizeDesc()
    {
        var words = new[]
        {
            new WordFrequency("a", 1),
            new WordFrequency("b", 5),
            new WordFrequency("c", 10),
        };

        var result = calculator.Calculate(words, "Arial", 16, 64);

        result.Select(w => w.FontSize).Should().BeInDescendingOrder();
    }

    [Test]
    public void Calculate_AllSameCount_DoesNotThrow()
    {
        var words = new[]
        {
            new WordFrequency("a", 3),
            new WordFrequency("b", 3),
        };

        var act = () => calculator.Calculate(words, "Arial", 16, 64);
        act.Should().NotThrow();
    }

    [TestCase(0, 64)]
    [TestCase(-1, 64)]
    [TestCase(64, 16)]
    public void Calculate_InvalidFontSizeRange_Throws(int min, int max)
    {
        var words = new[] { new WordFrequency("кот", 1) };

        var act = () => calculator.Calculate(words, "Arial", min, max);
        act.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Calculate_PixelSizePositive()
    {
        var words = new[] { new WordFrequency("кот", 1) };

        var result = calculator.Calculate(words, "Arial", 16, 64);

        result.Should().AllSatisfy(w =>
        {
            w.PixelSize.Width.Should().BeGreaterThan(0);
            w.PixelSize.Height.Should().BeGreaterThan(0);
        });
    }
}