using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Layout
{
    public class WordSize
    {
        public SizeF Size { get; }
        public float FontSize { get; }

        public WordSize(SizeF size, float fontSize)
        {
            Size = size;
            FontSize = fontSize;
        }
    }
}
