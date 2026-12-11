using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Render.Abstraction;

namespace TagsCloudVisualization.Render
{
    public class SkiaRender : IRender
    {
        public void Render(IReadOnlyList<PlacedWord> words, IColorScheme colors, IImageFormat format, string outputPath)
        {
            throw new NotImplementedException();
        }
    }
}
