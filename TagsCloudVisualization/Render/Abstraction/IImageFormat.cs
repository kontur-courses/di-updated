using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization.Render.Abstraction
{
    public interface IImageFormat
    {
        string Name { get; }
        string Extension { get; }
        void Save(SKBitmap bitmap, Stream stream);
    }
}
