using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class FrequencyColorSchemeTests
{
    private readonly FrequencyColorScheme scheme = new();

    [Test]
    public void PickColors_ShouldUseFirstColor_ForMostFrequentWord_Test()
    {
        var tags = CreateTags(10, 1);

        scheme
            .PickColors(tags, [Color.Red, Color.Green, Color.Blue])
            .First()
            .Should()
            .Be(Color.Red);
    }

    [Test]
    public void PickColors_ShouldUseLastColor_ForRarestWord_Test()
    {
        var tags = CreateTags(10, 1);

        scheme
            .PickColors(tags, [Color.Red, Color.Green, Color.Blue])
            .Last()
            .Should()
            .Be(Color.Blue);
    }

    private static List<Tag> CreateTags(params int[] frequencies)
    {
        return frequencies
            .Select((frequency, index) =>
                new Tag($"слово{index}", frequency, 10, new Rectangle(index * 10, 0, 10, 10)))
            .ToList();
    }
}
