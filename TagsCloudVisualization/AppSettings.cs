using System.Drawing;

public record AppSettings(
    string InputPath, string OutputPath,
    Size ImageSize, string FontFamily,
    float MinFontSize, float MaxFontSize,
    Color BackgroundColor,
    string StopWordsPath = AppSettings.DefaultStopWordsPath,
    string Coloring = "mono",
    string TextColors = "Black")
{
    public const string DefaultStopWordsPath = "WordWorker/Dictionary/StopWords.txt";
}
