using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Render.Abstraction;

namespace TagsCloudVisualization.Render
{
    public interface IRender
    {
        void Render(
            IReadOnlyList<PlacedWord> words,
            IColorScheme colors,
            IImageFormat format,
            string outputPath);
    }
}