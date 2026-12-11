using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Layout.Abstraction;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Layout
{
    public class WordSizeCalculator : ISizeCalculator
    {
        public IReadOnlyList<WordWithSize> Calculate(
            IReadOnlyList<WordFrequency> words,
            string fontFamily,
            int minFontSize,
            int maxFontSize)
        {
            throw new NotImplementedException();
        }
    }
}
