using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Render.Abstraction;

namespace TagsCloudVisualization.Render
{
    public class SavePngFormat : IImageFormat
    {
        public string Name => "png";
        public string Extension => ".png";

        public void Save(SKBitmap bitmap, Stream stream)
        {
            throw new NotImplementedException();
        }
    }
}
 