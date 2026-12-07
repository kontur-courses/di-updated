using System.Drawing.Imaging;

namespace TagsCloudDesktopVisualizator.Abstractions;

public interface ICloudGeneratorView
{
    event EventHandler? InputFileRequested;
    event EventHandler? GenerateRequested;
    event EventHandler? SaveRequested;
    event EventHandler? TextColorRequested;
    event EventHandler? BackgroundColorRequested;

    string InputPath { get; set; }
    string FontFamily { get; }
    int ImageWidth { get; }
    int ImageHeight { get; }
    Color TextColor { get; }
    Color BackgroundColor { get; }
    int MinFontSize { get; }
    int MaxFontSize { get; }
    double SpiralStep { get; }
    double RadiusOffset { get; }
    int Indent { get; }

    string? SelectInputFile();
    (string?, ImageFormat?) SelectOutputFile();
    Color? SelectColor(Color currentColor);
    void SetTextColor(Color color);
    void SetBackgroundColor(Color color);
    void SetProcessing(bool processing, string status);
    void SetSaveEnabled(bool enabled);
    void ShowPreview(Bitmap? image);
    void ShowError(string message);
}
