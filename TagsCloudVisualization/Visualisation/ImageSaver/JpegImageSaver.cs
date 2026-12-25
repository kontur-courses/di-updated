using System.Drawing;
using System.Drawing.Imaging;
using TagsCloudVisualization.Visualisation.Abstraction;

namespace TagsCloudVisualization.Visualisation.ImageSaver
{
    public class JpegImageSaver : IImageSaver
    {
        private readonly int _quality;

        public IReadOnlyCollection<string> SupportedExtensions => [".jpg", ".jpeg"];

        public JpegImageSaver(int quality = 90)
        {
            if (quality < 1 || quality > 100)
                throw new ArgumentOutOfRangeException(nameof(quality),
                    "Quality must be between 1 and 100");

            _quality = quality;
        }

        public void Save(Image image, string filePath)
        {
            ArgumentNullException.ThrowIfNull(image);
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

            using var bitmap = new Bitmap(image.Width, image.Height, PixelFormat.Format24bppRgb);
            using (var graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.DrawImage(image, 0, 0);
            }

            var jpegCodec = GetEncoder(ImageFormat.Jpeg);
            var encoderParameters = new EncoderParameters(1) {Param = [new EncoderParameter(Encoder.Quality, _quality)]};

            bitmap.Save(filePath, jpegCodec, encoderParameters);
        }

        private static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            var codecs = ImageCodecInfo.GetImageDecoders();
            return codecs.First(codec => codec.FormatID == format.Guid);
        }
    }
}