using System.Drawing;
using SkiaSharp;

namespace TagsCloudVisualization;

public class ConsoleClient
{
    public Settings GetSettings()
    {
        var inputPath = PromptInputFile();

        var fileName = PromptString("Output file name (saved to Images/)", "cloud.png");
        if (!fileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
            fileName += ".png";

        var imagesDir = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Images");
        Directory.CreateDirectory(imagesDir);
        var outputPath = Path.Combine(imagesDir, fileName);

        var width = PromptInt("Image width", 800, min: 1);
        var height = PromptInt("Image height", 600, min: 1);
        var fontFamily = PromptString("Font family", "Arial");
        var backgroundColor = PromptColor("Background color", "#FFFFFF");
        var minFontSize = PromptInt("Min font size", 16, min: 1);
        var maxFontSize = PromptInt("Max font size", 64, min: minFontSize);
        var indent = PromptInt("Indent", 2, min: 0);

        return new Settings
        {
            InputPath = inputPath,
            OutputPath = outputPath,
            ImageSize = new Size(width, height),
            BackgroundColor = backgroundColor,
            FontFamily = fontFamily,
            MinFontSize = minFontSize,
            MaxFontSize = maxFontSize,
            Indent = indent,
        };
    }

    private static string PromptInputFile()
    {
        while (true)
        {
            var path = PromptString("Input file path");
            if (path.Length == 0)
            {
                Console.WriteLine("Path cannot be empty");
                continue;
            }
            if (!File.Exists(path))
            {
                Console.WriteLine($"File not found: {path}");
                continue;
            }
            return path;
        }
    }

    private static string PromptString(string prompt, string? defaultValue = null)
    {
        Console.Write(defaultValue is null ? $"{prompt}: " : $"{prompt} default: [{defaultValue}]: ");
        var input = Console.ReadLine()?.Trim();
        return string.IsNullOrEmpty(input) ? defaultValue ?? "" : input;
    }

    private static int PromptInt(string prompt, int defaultValue, int min)
    {
        while (true)
        {
            var input = PromptString(prompt, defaultValue.ToString());
            if (int.TryParse(input, out var value) && value >= min)
                return value;
            Console.WriteLine($"Expected integer >= {min}");
        }
    }

    private static SKColor PromptColor(string prompt, string defaultValue)
    {
        while (true)
        {
            var input = PromptString(prompt, defaultValue);
            if (SKColor.TryParse(input, out var color))
                return color;
            Console.WriteLine("Expected hex color like #FFFFFF");
        }
    }
}