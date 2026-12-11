using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Preprocessing;

namespace TagsCloudContainer.Tests.Preprocessing;

[TestFixture]
public class BoringWordsFilterTests
{
    private readonly BoringWordsFilter filter = new();

    [TestCase("в")]
    [TestCase("the")]
    public void IsAllowed_ShouldReturnFalse_WhenWordIsBoring_Test(string word)
    {
        filter
            .IsAllowed(word, PreprocessingSettings.Default)
            .Should()
            .BeFalse();
    }
}
