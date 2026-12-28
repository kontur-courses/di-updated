using Autofac.Features.Indexed;
using SkiaSharp;
using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Drawing;
using TagsCloudVisualization.Interfaces;
using TagsCloudVisualization.Text;

namespace TagsCloudVisualization;

/// <summary>
/// Строит все варианты облака за одно чтение слов
/// </summary>
public sealed class CloudGenerator(WordCounter counter,
    IIndex<string, Func<ICloudLayouter>> layouts, CloudImage cloud,
    IIndex<string, SKEncodedImageFormat> formats)
{
    /// <summary>
    /// Один раз считает частоты слов и сохраняет картинки в указанную папку
    /// </summary>
    public void Generate(IWordReader reader, CloudConfig config, string directory)
    {
        var words = counter.Count(reader.Read(), config);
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