using System;
using SixLabors.ImageSharp;
using WordCloudGenerator.Rendering.Interfaces;
using WordCloudGenerator.Words;

namespace WordCloudGenerator.Rendering
{
    internal class RandomPaletteScheme : IColorScheme
    {
        private readonly Color[] palette;

        public RandomPaletteScheme(Color[] palette)
        {
            if (palette is null || palette.Length == 0)
                throw new ArgumentException("Palette must have one or more colors");
            this.palette = palette;
        }

        public Color GetColor(Word word, int maxFrequency, Random random)
        {
            if (random is null)
                throw new ArgumentNullException();
            return palette[random.Next(palette.Length)];
        }
    }
}