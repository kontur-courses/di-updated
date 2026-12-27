using Autofac.Features.Indexed;
using SkiaSharp;
using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Drawing;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Text;

namespace TagsCloudVisualization;

/// <summary>
/// Строит все варианты облака за одно чтение исходного файла
/// </summary>
public sealed class CloudGenerator(IIndex<string, IWordReader> readers, WordCounter counter,
    IIndex<string, Func<ICloudLayouter>> layouts, CloudImage cloud,
    IIndex<string, SKEncodedImageFormat> formats)
{
    /// <summary>
    /// Относительные пути к тексту и картинкам отсчитываются от папки с настройками
    /// </summary>
    public void Generate(CloudConfig config, string directory)
    {
        var path = Path.GetFullPath(config.InputFile, directory);
        var reader = readers[Path.GetExtension(path).ToLowerInvariant()];
        var words = counter.Count(reader.Read(path), config);
        foreach (var image in config.Images)
        {
            var output = Path.GetFullPath(image.FileName, directory);
            var format = formats[Path.GetExtension(output).ToLowerInvariant()];

            // У каждой картинки свой раскладчик, иначе в нём останутся места, занятые предыдущим облаком
            var layouter = layouts[image.Layout]();
            using var bitmap = cloud.Draw(words, image, layouter);
            using var data = bitmap.Encode(format, 95);
            Directory.CreateDirectory(Path.GetDirectoryName(output)!);
            using var stream = File.Create(output);
            data.SaveTo(stream);
        }
    }
}