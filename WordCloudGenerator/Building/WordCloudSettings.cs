using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordCloudGenerator.Rendering;

namespace WordCloudGenerator.Building
{
    public class WordCloudSettings
    {
        public string SourcePath { get; init; }
        public string OutputPath { get; init; }
        public PointF Center { get; init; }
        public WordCloudRenderSettings Render { get; init; }
    }
}
