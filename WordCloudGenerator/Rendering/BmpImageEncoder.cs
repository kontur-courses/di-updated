using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Rendering
{
    internal class BmpImageEncoder : IImageEncoder
    {
        public void Save(Image image, string path) 
            => image.SaveAsBmp(path);
    }
}
