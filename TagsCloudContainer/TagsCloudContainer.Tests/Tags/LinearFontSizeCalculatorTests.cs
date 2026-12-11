using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Tests.Tags;

[TestFixture]
public class LinearFontSizeCalculatorTests
{
    private static readonly FontSettings fontSettings = new("Arial", 10, 50, LinearFontSizeCalculator.Name);
    private static readonly FrequencyRange range = new(1, 5);

    private readonly LinearFontSizeCalculator calculator = new();

    [Test]
    public void Calculate_ShouldReturnMinSize_ForRarestWord_Test()
    {
        calculator
            .Calculate(1, range, fontSettings)
            .Should()
            .Be(10);
    }

    [Test]
    public void Calculate_ShouldReturnMaxSize_ForMostFrequentWord_Test()
    {
        calculator
            .Calculate(5, range, fontSettings)
            .Should()
            .Be(50);
    }
}
