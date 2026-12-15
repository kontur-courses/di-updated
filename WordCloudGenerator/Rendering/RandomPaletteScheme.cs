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
            this.palette = palette;
        }

        public Color GetColor(Word word, int maxFrequency, Random random)
        {
            throw new NotImplementedException();
        }
    }
}