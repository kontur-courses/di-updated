using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordCloudGenerator.Building;

namespace WordCloudGenerator.Rendering.Interfaces
{
    public interface IWordCloudRenderer
    {
        void Render(
            IReadOnlyList<WordLayout> layouts,
            WordCloudRenderSettings settings,
            string outputPath);
    }
}
