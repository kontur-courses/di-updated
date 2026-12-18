using AwesomeAssertions;
using FractalPainting.Infrastructure.WordTransformers;

namespace di.Tests;

public class LowerCaseTransformerTests
{
    [TestCase("ЁлКа", "ёлка")]
    [TestCase("CLOUD", "cloud")]
    [TestCase("облако", "облако")]
    public void Transform_ReturnsLowerCaseWord(string word, string expected)
    {
        var transformer = new LowerCaseTransformer();

        transformer.Transform(word).Should().Be(expected);
    }
}
