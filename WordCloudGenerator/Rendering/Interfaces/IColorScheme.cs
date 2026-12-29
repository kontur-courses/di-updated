using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordCloudGenerator.Words;

namespace WordCloudGenerator.Rendering.Interfaces
{
    public interface IColorScheme
    {
        Color GetColor(Word word, int maxFrequency, Random random);
    }
}
