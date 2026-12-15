using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Rendering
{
    public class WordCloudRenderSettings
    {
        public int? ImageWidth { get; init; }
        public int? ImageHeight { get; init; }
        public int Padding { get; init; }
        public Color BackgroundColor { get; init; }
        public FontSettings Font { get; init; }
        public int ColorSeed { get; init; }
    }
}
