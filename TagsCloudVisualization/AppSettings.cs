using System.Drawing;

public record AppSettings(
    string InputPath, string OutputPath,
    Size ImageSize, string FontFamily,
    float MinFontSize, float MaxFontSize,
    Color BackgroundColor,
    string StopWordsPath = AppSettings.DefaultStopWordsPath,
    string Coloring = "mono",
    string TextColors = "Black",
    string Transformers = "lower",
    string DictionaryPath = AppSettings.DefaultDictionaryPath)
{
    public const string DefaultStopWordsPath = "WordWorker/Dictionary/StopWords.txt";

    public const string DefaultDictionaryPath = "WordWorker/Dictionary/Ru/index.dic";

}
