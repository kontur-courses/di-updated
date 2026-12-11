using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Tests.Tags;

[TestFixture]
public class TagsBuilderTests
{
    private static readonly FontSettings fontSettings = new("Arial", 10, 50, LinearFontSizeCalculator.Name);

    private readonly TagsBuilder builder = new(
        new FontSizeCalculatorSelector([new LinearFontSizeCalculator()]),
        new GraphicsWordMeasurer(),
        new CloudLayouterFactorySelector([new CircularCloudLayouterFactory()]));

    [Test]
    public void Build_ShouldGiveBiggerFont_ToMoreFrequentWord_Test()
    {
        WordFrequency[] words = [new("облако", 3), new("тег", 2), new("слово", 1)];

        var tags = builder.Build(words, fontSettings, LayoutSettings.Default);

        tags
            .Select(tag => tag.FontSize)
            .Should()
            .Equal(50, 30, 10);
    }
}
