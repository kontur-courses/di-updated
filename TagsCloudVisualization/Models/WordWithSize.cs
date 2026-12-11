using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization.Models
{
    public record WordWithSize(string Text, int FontSize, Size PixelSize);
}
