using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Analysis;

namespace TagsCloudContainer.Tests.Analysis;

[TestFixture]
public class LinearFontSizeCalculator_Tests
{
    private readonly LinearFontSizeCalculator calculator = new();

    [Test]
    public void Calculate_MinAndMaxFrequency_ReturnsBoundaryFontSizes()
    {
        calculator.Calculate(1, 1, 10, 12f, 48f).Should().Be(12f);
        calculator.Calculate(10, 1, 10, 12f, 48f).Should().Be(48f);
    }

    [Test]
    public void Calculate_IntermediateFrequency_InterpolatesLinearly()
    {
        var size = calculator.Calculate(6, 2, 10, 10f, 50f);

        size.Should().BeApproximately(30f, 0.001f);
    }

    [Test]
    public void Calculate_EqualMinAndMaxFrequency_ReturnsMaxFontSize()
    {
        var size = calculator.Calculate(5, 5, 5, 12f, 48f);

        size.Should().Be(48f);
    }

    [TestCase(0, 1, 10, 10f, 50f)]
    [TestCase(11, 1, 10, 10f, 50f)]
    [TestCase(5, 6, 4, 10f, 50f)]
    [TestCase(5, 1, 10, 0f, 50f)]
    [TestCase(5, 1, 10, 50f, 10f)]
    [TestCase(5, 1, 10, float.NaN, 50f)]
    public void Calculate_InvalidArguments_ThrowsArgumentOutOfRangeException(
        int frequency,
        int minFrequency,
        int maxFrequency,
        float minFontSize,
        float maxFontSize)
    {
        var act = () => calculator.Calculate(frequency, minFrequency, maxFrequency, minFontSize, maxFontSize);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
