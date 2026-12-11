using FluentAssertions;
using TagsCloud.Core.Rendering;

namespace TagsCloud.Tests.Rendering;

[TestFixture]
public class GraphicsTextMeasurerTests
{
    private GraphicsTextMeasurer measurer;

    [SetUp]
    public void SetUp()
    {
        measurer = new();
    }

    [Test]
    public void Measure_ShouldReturnPositiveSize_ForNonEmptyWord()
    {
        var size = measurer.Measure("architecture", "Arial", 24f);

        size.Width.Should().BeGreaterThan(0);
        size.Height.Should().BeGreaterThan(0);
    }

    [Test]
    public void Measure_ShouldReturnLargerWidth_ForLongerWord()
    {
        var shortSize = measurer.Measure("cat", "Arial", 24f);
        var longSize = measurer.Measure("architecture", "Arial", 24f);

        longSize.Width.Should().BeGreaterThan(shortSize.Width);
    }

    [Test]
    public void Measure_ShouldReturnLargerHeight_ForLargerFontSize()
    {
        var smallFont = measurer.Measure("word", "Arial", 14f);
        var largeFont = measurer.Measure("word", "Arial", 48f);

        largeFont.Height.Should().BeGreaterThan(smallFont.Height);
        largeFont.Width.Should().BeGreaterThan(smallFont.Width);
    }

    [TestCase(0f)]
    [TestCase(-10f)]
    public void Measure_ShouldThrowArgumentOutOfRangeException_WhenFontSizeIsNotPositive(float fontSize)
    {
        var action = () => measurer.Measure("word", "Arial", fontSize);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }
}
