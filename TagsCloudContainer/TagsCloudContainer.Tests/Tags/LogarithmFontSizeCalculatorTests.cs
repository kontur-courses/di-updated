using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Tests.Tags;

[TestFixture]
public class LogarithmFontSizeCalculatorTests
{
    private static readonly FontSettings fontSettings = new("Arial", 10, 50, LogarithmFontSizeCalculator.Name);
    private static readonly FrequencyRange range = new(1, 100);

    private readonly LogarithmFontSizeCalculator calculator = new();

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
            .Calculate(100, range, fontSettings)
            .Should()
            .Be(50);
    }

    [Test]
    public void Calculate_ShouldReturnMiddleSize_ForGeometricMeanFrequency_Test()
    {
        calculator
            .Calculate(10, range, fontSettings)
            .Should()
            .BeApproximately(30, 0.001f);
    }
}
