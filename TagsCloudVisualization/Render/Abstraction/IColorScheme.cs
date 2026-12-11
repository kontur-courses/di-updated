using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization.Render.Abstraction
{
    public interface IColorScheme
    {
        SKColor Next(int rank, int total);
    }
}
