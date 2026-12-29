using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Rendering
{
    public class FontSettings
    {
        public string Family { get; init; }
        public float MinSize { get; init; }
        public float MaxSize { get; init; }
        public Color DefaultColor { get; init; } 
    }
}
