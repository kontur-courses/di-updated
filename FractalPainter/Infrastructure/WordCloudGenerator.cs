using System.Drawing;
using System.Drawing.Imaging;

namespace FractalPainting.Infrastructure;

public class WordCloudGenerator(
    WordCloudRenderer wordCloudRenderer,
    WordCloudDataProvider wordCloudDataProvider)
{
    public Bitmap Generate(string wordsFilePath, WordCloudDrawingConfig config)
    {
        var wordsWithSize = wordCloudDataProvider.ProcessFileToWordsWithSize(
            wordsFilePath,
            config.MinWordSizePt,
            config.MaxWordSizePt);

        return wordCloudRenderer.CreateTagCloudBitmap(
            wordsWithSize, config);
    }

    public void DrawInFile(
        string wordsFilePath,
        string outputImagePath,
        WordCloudDrawingConfig config)
    {
        using var bitmap = Generate(wordsFilePath, config);
        bitmap.Save(outputImagePath, ImageFormat.Png);
    }
}