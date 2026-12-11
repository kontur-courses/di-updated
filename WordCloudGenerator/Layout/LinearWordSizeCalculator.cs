using System;
using SixLabors.ImageSharp;
using WordCloudGenerator.Layout.Interfaces;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Words;

namespace WordCloudGenerator.Layout
{
    internal class LinearWordSizeCalculator : IWordSizeCalculator
    {
        public SizeF Calculate(Word word, int maxFrequency, FontSettings font)
        {
            throw new NotImplementedException();
        }
    }
}