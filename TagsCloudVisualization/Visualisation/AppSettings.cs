using System.Drawing;

public record AppSettings(
            string InputPath, string OutputPath,
            Size ImageSize, string FontFamily,
            float MinFontSize, float MaxFontSize,
            Color BackgroundColor);