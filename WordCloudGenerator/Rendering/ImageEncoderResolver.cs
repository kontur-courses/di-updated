using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WordCloudGenerator.Rendering.Interfaces;

namespace WordCloudGenerator.Rendering
{
    internal class ImageEncoderResolver : IImageEncoderResolver
    {
        private readonly Dictionary<string, IImageEncoder> encoders;

        public ImageEncoderResolver()
        {
            encoders = new Dictionary<string, IImageEncoder>(StringComparer.OrdinalIgnoreCase)
            {
                [".png"] = new PngImageEncoder(),
                [".jpg"] = new JpegImageEncoder(),
                [".jpeg"] = new JpegImageEncoder(),
                [".bmp"] = new BmpImageEncoder(),
            };
        }

        public IImageEncoder Resolve(string path)
        {
            var ext = Path.GetExtension(path);
            if (!encoders.TryGetValue(ext, out var encoder))
                throw new NotSupportedException($"Unsupported image format");
            return encoder;
        }
    }
}
