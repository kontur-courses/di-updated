using System.Drawing;
using FluentAssertions;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;

namespace TagsCloud.Tests.Layout;

[TestFixture]
public class CloudLayoutBuilderTests
{
    [Test]
    public void Build_ShouldReturnEmptyLayout_WhenWordsListIsEmpty()
    {
        var builder = new CloudLayoutBuilder([new CircularLayouterFactory()], new FixedRatioTextMeasurer());
        var settings = new CloudGenerationSettings();

        var layout = builder.Build([], settings);

        layout.Words.Should().BeEmpty();
        layout.BoundingBox.Should().Be(Rectangle.Empty);
    }

    [Test]
    public void Build_ShouldPlaceAllWordsWithPaddingComputeBoundingBoxAndHaveNoOverlaps()
    {
        var builder = new CloudLayoutBuilder([new CircularLayouterFactory()], new FixedRatioTextMeasurer());
        var settings = new CloudGenerationSettings { WordPadding = 4 };
        var words = new[]
        {
            new WeightedWord("architecture", 5, 48f),
            new WeightedWord("dependency", 3, 32f),
            new WeightedWord("injection", 2, 24f),
            new WeightedWord("cloud", 1, 16f)
        };

        var layout = builder.Build(words, settings);

        layout.Words.Should().HaveCount(words.Length);
        layout.Words.Select(w => w.Word).Should().Equal("architecture", "dependency", "injection", "cloud");

        for (var i = 0; i < layout.Words.Count; i++)
        {
            var bounds = layout.Words[i].Bounds;
            layout.BoundingBox.Contains(bounds).Should().BeTrue();
            bounds.Width.Should().BeGreaterThan(settings.WordPadding * 2);
            bounds.Height.Should().BeGreaterThan(settings.WordPadding * 2);

            for (var j = i + 1; j < layout.Words.Count; j++)
            {
                bounds.IntersectsWith(layout.Words[j].Bounds).Should().BeFalse();
            }
        }
    }

    [Test]
    public void Build_ShouldCreateFreshLayouterPerCall_SoMultipleCloudsDoNotInterfere()
    {
        var builder = new CloudLayoutBuilder([new CircularLayouterFactory()], new FixedRatioTextMeasurer());
        var settings = new CloudGenerationSettings();
        var words = new[]
        {
            new WeightedWord("alpha", 3, 36f),
            new WeightedWord("beta", 2, 24f),
            new WeightedWord("gamma", 1, 14f)
        };

        var firstLayout = builder.Build(words, settings);
        var secondLayout = builder.Build(words, settings);

        secondLayout.Words.Should().Equal(firstLayout.Words);
        secondLayout.BoundingBox.Should().Be(firstLayout.BoundingBox);
    }

    [Test]
    public void Build_ShouldSelectLayouterFactoryByAlgorithmNameIgnoringCase()
    {
        var stubBounds = new Rectangle(10, 20, 30, 40);
        var customFactory = new StubLayouterFactory("Custom", new StubLayouter(stubBounds));
        var builder = new CloudLayoutBuilder([new CircularLayouterFactory(), customFactory], new FixedRatioTextMeasurer());
        var settings = new CloudGenerationSettings { Algorithm = "CUSTOM" };

        var layout = builder.Build([new WeightedWord("word", 1, 20f)], settings);

        layout.Words.Should().ContainSingle().Which.Bounds.Should().Be(stubBounds);
        layout.BoundingBox.Should().Be(stubBounds);
    }

    [Test]
    public void Build_ShouldThrowNotSupportedException_WhenAlgorithmIsUnknown()
    {
        var builder = new CloudLayoutBuilder([new CircularLayouterFactory()], new FixedRatioTextMeasurer());
        var settings = new CloudGenerationSettings { Algorithm = "nonexistent" };

        var action = () => builder.Build([], settings);

        action.Should().Throw<NotSupportedException>();
    }

    [Test]
    public void Constructor_ShouldThrowArgumentException_WhenDuplicateAlgorithmsRegistered()
    {
        var factory1 = new StubLayouterFactory("circular", new StubLayouter(Rectangle.Empty));
        var factory2 = new StubLayouterFactory("CIRCULAR", new StubLayouter(Rectangle.Empty));

        var action = () => new CloudLayoutBuilder([factory1, factory2], new FixedRatioTextMeasurer());

        action.Should().Throw<ArgumentException>();
    }

    private class FixedRatioTextMeasurer : ITextMeasurer
    {
        public Size Measure(string text, string fontFamily, float fontSize) =>
            new((int)Math.Ceiling(text.Length * fontSize * 0.6f), (int)Math.Ceiling(fontSize));
    }

    private class StubLayouterFactory(string algorithmName, ICloudLayouter layouter) : ILayouterFactory
    {
        public string AlgorithmName => algorithmName;
        public ICloudLayouter Create(CloudGenerationSettings settings) => layouter;
    }

    private class StubLayouter(Rectangle fixedRect) : ICloudLayouter
    {
        public Rectangle PutNextRectangle(Size rectangleSize) => fixedRect;
    }
}
