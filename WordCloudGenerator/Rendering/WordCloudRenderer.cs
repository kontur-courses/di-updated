using System;
using System.Collections.Generic;
using WordCloudGenerator.Building;
using WordCloudGenerator.Rendering.Interfaces;

namespace WordCloudGenerator.Rendering
{
    internal class WordCloudRenderer : IWordCloudRenderer
    {
        private readonly IColorScheme colorScheme;

        public WordCloudRenderer(IColorScheme colorScheme)
        {
            this.colorScheme = colorScheme;
        }

        public void Render(
            IReadOnlyList<WordLayout> layouts,
            WordCloudRenderSettings settings,
            string outputPath)
        {
            throw new NotImplementedException();
        }
    }
}