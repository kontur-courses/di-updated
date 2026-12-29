using System;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Words;

namespace WordCloudGeneratorTests.Rendering
{
    [TestFixture]
    public class RandomPaletteScheme_Should
    {
        private readonly Color[] palette = { Color.Red, Color.Green, Color.Blue };

        [Test]
        public void GetColor_ReturnsColorFromPalette()
        {
            var scheme = new RandomPaletteScheme(palette);
            var random = new Random(42);

            var color = scheme.GetColor(new Word("кот", 1), 10, random);

            palette.Should().Contain(color);
        }

        [Test]
        public void GetColor_IsDeterministic_ForSameSeed()
        {
            var scheme = new RandomPaletteScheme(palette);
            var a = scheme.GetColor(new Word("кот", 1), 10, new Random(42));
            var b = scheme.GetColor(new Word("кот", 1), 10, new Random(42));

            a.Should().Be(b);
        }

        [Test]
        public void Ctor_EmptyPalette_Throws()
        {
            new Action(() => new RandomPaletteScheme(Array.Empty<Color>()))
                .Should().Throw<ArgumentException>();
        }

        [Test]
        public void Ctor_NullPalette_Throws()
        {
            new Action(() => new RandomPaletteScheme(null))
                .Should().Throw<ArgumentException>();
        }

        [Test]
        public void GetColor_NullRandom_Throws()
        {
            var scheme = new RandomPaletteScheme(palette);

            scheme.Invoking(s => s.GetColor(new Word("кот", 1), 10, null))
                .Should().Throw<ArgumentNullException>();
        }
    }
}