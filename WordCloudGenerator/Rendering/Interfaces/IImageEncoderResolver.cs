using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Rendering.Interfaces
{
    public interface IImageEncoderResolver
    {
        IImageEncoder Resolve(string path);
    }
}
