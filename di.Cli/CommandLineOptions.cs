namespace di.Cli;

using CommandLine;

public class CommandLineOptions
{
    [Option('i', "input", Required = true, HelpText = "Путь к файлу")]
    public string InputPath { get; set; } = null!;

    [Option('o', "output", Required = true, HelpText = "Путь к выходному файлу")]
    public string OutputPath { get; set; } = null!;

    [Option('w', "width", Required = true, HelpText = "Ширина изображения")]
    public int Width { get; set; }

    [Option('h', "height", Required = true, HelpText = "Высота изображения")]
    public int Height { get; set; }

    [Option("font", Default = "Arial", HelpText = "Шрифт")]
    public string FontFamily { get; set; } = null!;

    [Option("font-color", Default = "Black", HelpText = "Цвет текста")]
    public string FontColor { get; set; } = null!;

    [Option("background-color", Default = "White", HelpText = "Цвет фона")]
    public string BackgroundColor { get; set; } = null!;

    [Option("min-size", Default = 20, HelpText = "Размер в пт самого редкого слова")]
    public int MinWordSizePt { get; set; }

    [Option("max-size", Default = 100, HelpText = "Размер в пт самого часто встречающегося слова")]
    public int MaxWordSizePt { get; set; }
    
    [Option("spacing", Default = 5, HelpText = "Расстояние между словами в облаке")]
    public int Spacing { get; set; }
}