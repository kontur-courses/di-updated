using System.Drawing;
using FluentAssertions;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;

namespace TagsCloud.Tests.Layout;

[TestFixture]
public class CircularLayouterFactoryTests
{
    private CircularLayouterFactory factory;

    [SetUp]
    public void SetUp()
    {
        factory = new();
    }

    [Test]
    public void AlgorithmName_ShouldBeCircular()
    {
        factory.AlgorithmName.Should().Be("circular");
    }

    [Test]
    public void Create_ShouldUseDefaultCenterAndSpiralParameters_WhenParametersAreEmpty()
    {
        var layouter = factory.Create(new CloudGenerationSettings());

        var firstRect = layouter.PutNextRectangle(new Size(20, 10));

        firstRect.Should().Be(new Rectangle(-10, -5, 20, 10));
    }

    [Test]
    public void Create_ShouldReadCenterAndSpiralParametersCaseInsensitively()
    {
        var settings = new CloudGenerationSettings
        {
            AlgorithmParameters = new Dictionary<string, string>
            {
                ["Radius-Step"] = "0.75",
                ["ANGLE-STEP"] = "0.1",
                ["Center-X"] = "100",
                ["center-y"] = "-50"
            }
        };

        var layouter = factory.Create(settings);
        var firstRect = layouter.PutNextRectangle(new Size(40, 20));

        firstRect.Should().Be(new Rectangle(80, -60, 40, 20));
    }

    [Test]
    public void Create_ShouldThrowArgumentException_WhenAlgorithmParameterIsInvalid()
    {
        var settings = new CloudGenerationSettings
        {
            AlgorithmParameters = new Dictionary<string, string>
            {
                [CircularLayouterFactory.RadiusStepParameter] = "not-a-number"
            }
        };

        var action = () => factory.Create(settings);

        action.Should().Throw<ArgumentException>();
    }
}
