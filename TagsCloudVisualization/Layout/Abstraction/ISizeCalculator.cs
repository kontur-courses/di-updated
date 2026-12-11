using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Layout.Abstraction
{
    public interface ISizeCalculator
    {
        IReadOnlyList<WordWithSize> Calculate(
            IReadOnlyList<WordFrequency> words,
            string fontFamily,
            int minFontSize,
            int maxFontSize);
    }
}
