using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.FileFormater.WordWorker;

namespace TagsCloudVisualization.Abstraction
{
    public interface ICloudLayuoter
    {
        IDictionary<string, (Rectangle Rect, Font Font)> Layout(
            IEnumerable<WordFrequency> frequencies,
            Font baseFont,
            Size imageSize);
    }
}
