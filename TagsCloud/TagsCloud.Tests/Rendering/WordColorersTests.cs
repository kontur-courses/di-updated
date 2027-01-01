using System.Drawing;
using FluentAssertions;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering.Colorers;

namespace TagsCloud.Tests.Rendering;

[TestFixture]
public class WordColorersTests
{
    [Test]
    public void FrequencyGradientWordColorer_ShouldInterpolateFromSecondaryToForeground()
    {
        var colorer = new FrequencyGradientWordColorer();
        var rare = new PlacedWord("rare", 2, 14f, new Rectangle(0, 0, 40, 20));
        var mid = new PlacedWord("mid", 6, 32f, new Rectangle(40, 0, 40, 20));
        var frequent = new PlacedWord("frequent", 10, 50f, new Rectangle(80, 0, 60, 20));
        var layout = new CloudLayout([frequent, mid, rare], new Rectangle(0, 0, 140, 20));
        var settings = new CloudGenerationSettings
        {
            ForegroundColor = Color.FromArgb(200, 100, 0),
            ColoringParameters = new Dictionary<string, string>
            {
                [FrequencyGradientWordColorer.SecondaryColorParameter] = "#0000C8"
            }
        };

        var colors = colorer.GetColors(layout, settings);

        colorer.Name.Should().Be(FrequencyGradientWordColorer.StrategyName);
        colors.Select(c => c.ToArgb()).Should().Equal(
            Color.FromArgb(200, 100, 0).ToArgb(),
            Color.FromArgb(100, 50, 100).ToArgb(),
            Color.FromArgb(0, 0, 200).ToArgb());
    }

    [Test]
    public void FrequencyGradientWordColorer_ShouldReturnForegroundColor_WhenFrequenciesAreEqual()
    {
        var colorer = new FrequencyGradientWordColorer();
        var word1 = new PlacedWord("alpha", 4, 24f, new Rectangle(0, 0, 40, 20));
        var word2 = new PlacedWord("beta", 4, 24f, new Rectangle(40, 0, 40, 20));
        var layout = new CloudLayout([word1, word2], new Rectangle(0, 0, 80, 20));
        var settings = new CloudGenerationSettings { ForegroundColor = Color.DarkGreen };

        var colors = colorer.GetColors(layout, settings);

        colors.Should().Equal(Color.DarkGreen, Color.DarkGreen);
    }

    [Test]
    public void FrequencyGradientWordColorer_ShouldThrowArgumentException_WhenSecondaryColorIsInvalid()
    {
        var colorer = new FrequencyGradientWordColorer();
        var word = new PlacedWord("word", 1, 20f, new Rectangle(0, 0, 40, 20));
        var layout = new CloudLayout([word], word.Bounds);
        var settings = new CloudGenerationSettings
        {
            ColoringParameters = new Dictionary<string, string>
            {
                [FrequencyGradientWordColorer.SecondaryColorParameter] = "NotAColor"
            }
        };

        var action = () => colorer.GetColors(layout, settings);

        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void FrequencyGradientWordColorer_ShouldUseDerivedSecondaryColor_WhenNotConfigured()
    {
        var colorer = new FrequencyGradientWordColorer();
        var rare = new PlacedWord("rare", 1, 14f, new Rectangle(0, 0, 40, 20));
        var frequent = new PlacedWord("frequent", 5, 48f, new Rectangle(40, 0, 60, 20));
        var layout = new CloudLayout([frequent, rare], new Rectangle(0, 0, 100, 20));
        var settings = new CloudGenerationSettings
        {
            BackgroundColor = Color.White,
            ForegroundColor = Color.Black
        };

        var colors = colorer.GetColors(layout, settings);

        colors.Select(c => c.ToArgb()).Should().Equal(
            Color.Black.ToArgb(),
            Color.FromArgb(255, 166, 166, 166).ToArgb());
    }

    [Test]
    public void RadialGradientWordColorer_ShouldInterpolateFromCenterToEdge()
    {
        var colorer = new RadialGradientWordColorer();
        var centerWord = new PlacedWord("center", 5, 36f, new Rectangle(-20, -10, 40, 20));
        var middleWord = new PlacedWord("middle", 3, 24f, new Rectangle(30, -10, 40, 20));
        var edgeWord = new PlacedWord("edge", 1, 14f, new Rectangle(80, -10, 40, 20));
        var layout = new CloudLayout([centerWord, middleWord, edgeWord], new Rectangle(-120, -10, 240, 20));
        var settings = new CloudGenerationSettings
        {
            ForegroundColor = Color.FromArgb(200, 0, 0),
            ColoringParameters = new Dictionary<string, string>
            {
                [RadialGradientWordColorer.SecondaryColorParameter] = "#0000C8"
            }
        };

        var colors = colorer.GetColors(layout, settings);

        colorer.Name.Should().Be(RadialGradientWordColorer.StrategyName);
        colors.Select(c => c.ToArgb()).Should().Equal(
            Color.FromArgb(200, 0, 0).ToArgb(),
            Color.FromArgb(100, 0, 100).ToArgb(),
            Color.FromArgb(0, 0, 200).ToArgb());
    }

    [Test]
    public void RadialGradientWordColorer_ShouldReturnForegroundColor_WhenSingleWordAtCenter()
    {
        var colorer = new RadialGradientWordColorer();
        var word = new PlacedWord("solo", 1, 20f, new Rectangle(-20, -10, 40, 20));
        var layout = new CloudLayout([word], word.Bounds);
        var settings = new CloudGenerationSettings { ForegroundColor = Color.MidnightBlue };

        colorer.GetColors(layout, settings).Should().Equal(Color.MidnightBlue);
    }

    [Test]
    public void RadialGradientWordColorer_ShouldThrowArgumentException_WhenSecondaryColorIsInvalid()
    {
        var colorer = new RadialGradientWordColorer();
        var word = new PlacedWord("word", 1, 20f, new Rectangle(0, 0, 40, 20));
        var layout = new CloudLayout([word], word.Bounds);
        var settings = new CloudGenerationSettings
        {
            ColoringParameters = new Dictionary<string, string>
            {
                [GradientWordColorer.SecondaryColorParameter] = "NotAColor"
            }
        };

        var action = () => colorer.GetColors(layout, settings);

        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void PaletteWordColorer_ShouldSelectDeterministicColorsFromConfiguredPalette()
    {
        var colorer = new PaletteWordColorer();
        var words = Enumerable.Range(0, 12)
            .Select(i => new PlacedWord($"word{i}", 12 - i, 20f, new Rectangle(i * 10, 0, 10, 10)))
            .ToList();
        var layout = new CloudLayout(words, new Rectangle(0, 0, 120, 10));
        var allowed = new[] { Color.Crimson, Color.Teal, Color.Goldenrod }.Select(c => c.ToArgb()).ToHashSet();
        var settings = new CloudGenerationSettings
        {
            ColoringParameters = new Dictionary<string, string>
            {
                [PaletteWordColorer.PaletteParameter] = "Crimson, Teal, Goldenrod",
                [PaletteWordColorer.SeedParameter] = "42"
            }
        };

        var firstPass = colorer.GetColors(layout, settings).Select(c => c.ToArgb()).ToList();
        var secondPass = colorer.GetColors(layout, settings).Select(c => c.ToArgb()).ToList();

        colorer.Name.Should().Be(PaletteWordColorer.StrategyName);
        firstPass.Should().Equal(secondPass);
        firstPass.Should().AllSatisfy(argb => allowed.Should().Contain(argb));
        firstPass.Distinct().Count().Should().BeGreaterThan(1);
    }

    [Test]
    public void PaletteWordColorer_ShouldUseDefaultPalette_WhenPaletteParameterNotProvided()
    {
        var colorer = new PaletteWordColorer();
        var words = Enumerable.Range(0, 8)
            .Select(i => new PlacedWord($"word{i}", 1, 20f, new Rectangle(i * 10, 0, 10, 10)))
            .ToList();
        var layout = new CloudLayout(words, new Rectangle(0, 0, 80, 10));
        var expectedPalette = new[]
        {
            ColorTranslator.FromHtml("#e3fdfd"),
            ColorTranslator.FromHtml("#cbf1f5"),
            ColorTranslator.FromHtml("#a6e3e9"),
            ColorTranslator.FromHtml("#71c9ce")
        }.Select(c => c.ToArgb()).ToHashSet();

        var colors = colorer.GetColors(layout, new CloudGenerationSettings()).Select(c => c.ToArgb()).ToList();

        colors.Should().AllSatisfy(argb => expectedPalette.Should().Contain(argb));
        colors.Distinct().Count().Should().BeGreaterThan(1);
    }

    [Test]
    public void PaletteWordColorer_ShouldProduceDifferentColors_WhenSeedDiffers()
    {
        var colorer = new PaletteWordColorer();
        var words = Enumerable.Range(0, 12)
            .Select(i => new PlacedWord($"word{i}", 12 - i, 20f, new Rectangle(i * 10, 0, 10, 10)))
            .ToList();
        var layout = new CloudLayout(words, new Rectangle(0, 0, 120, 10));

        var firstColors = colorer.GetColors(layout, new CloudGenerationSettings
        {
            ColoringParameters = new Dictionary<string, string>
            {
                [PaletteWordColorer.PaletteParameter] = "Crimson, Teal, Goldenrod, Navy",
                [PaletteWordColorer.SeedParameter] = "1"
            }
        }).Select(c => c.ToArgb()).ToList();

        var secondColors = colorer.GetColors(layout, new CloudGenerationSettings
        {
            ColoringParameters = new Dictionary<string, string>
            {
                [PaletteWordColorer.PaletteParameter] = "Crimson, Teal, Goldenrod, Navy",
                [PaletteWordColorer.SeedParameter] = "2"
            }
        }).Select(c => c.ToArgb()).ToList();

        secondColors.Should().NotEqual(firstColors);
    }

    [Test]
    public void PaletteWordColorer_ShouldAvoidConsecutiveIdenticalColors_WhenPaletteHasMultipleColors()
    {
        var colorer = new PaletteWordColorer();
        var words = Enumerable.Range(0, 10)
            .Select(i => new PlacedWord($"word{i}", 10 - i, 20f, new Rectangle(i * 10, 0, 10, 10)))
            .ToList();
        var layout = new CloudLayout(words, new Rectangle(0, 0, 100, 10));
        var settings = new CloudGenerationSettings
        {
            ColoringParameters = new Dictionary<string, string>
            {
                [PaletteWordColorer.PaletteParameter] = "Red, Blue"
            }
        };

        var colors = colorer.GetColors(layout, settings).Select(c => c.ToArgb()).ToList();

        for (var i = 1; i < colors.Count; i++)
            colors[i].Should().NotBe(colors[i - 1]);
    }

    [Test]
    public void PaletteWordColorer_ShouldReturnSingleColor_WhenPaletteHasOneColor()
    {
        var colorer = new PaletteWordColorer();
        var words = Enumerable.Range(0, 3)
            .Select(i => new PlacedWord($"word{i}", 1, 20f, new Rectangle(i * 10, 0, 10, 10)))
            .ToList();
        var layout = new CloudLayout(words, new Rectangle(0, 0, 30, 10));
        var settings = new CloudGenerationSettings
        {
            ColoringParameters = new Dictionary<string, string>
            {
                [PaletteWordColorer.PaletteParameter] = "Crimson"
            }
        };

        var colors = colorer.GetColors(layout, settings).Select(c => c.ToArgb()).ToList();

        colors.Should().AllSatisfy(argb => argb.Should().Be(Color.Crimson.ToArgb()));
    }

    [TestCase("")]
    [TestCase("   ")]
    [TestCase("Red,,Blue")]
    [TestCase("Red,NotARealColor")]
    public void PaletteWordColorer_ShouldThrowArgumentException_WhenPaletteIsInvalid(string palette)
    {
        var colorer = new PaletteWordColorer();
        var word = new PlacedWord("word", 1, 20f, new Rectangle(0, 0, 40, 20));
        var layout = new CloudLayout([word], word.Bounds);
        var settings = new CloudGenerationSettings
        {
            ColoringParameters = new Dictionary<string, string>
            {
                [PaletteWordColorer.PaletteParameter] = palette
            }
        };

        var action = () => colorer.GetColors(layout, settings);

        action.Should().Throw<ArgumentException>();
    }
}
