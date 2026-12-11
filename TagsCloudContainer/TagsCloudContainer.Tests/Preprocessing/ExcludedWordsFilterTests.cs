using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Preprocessing;

namespace TagsCloudContainer.Tests.Preprocessing;

[TestFixture]
public class ExcludedWordsFilterTests
{
    private readonly ExcludedWordsFilter filter = new();

    [Test]
    public void IsAllowed_ShouldReturnFalse_WhenWordIsExcluded_Test()
    {
        var settings = new PreprocessingSettings(["облако", "тег"], 10);

        filter
            .IsAllowed("тег", settings)
            .Should()
            .BeFalse();
    }
}
