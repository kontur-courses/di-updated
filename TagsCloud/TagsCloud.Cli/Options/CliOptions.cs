using CommandLine;
using TagsCloud.Core.Rendering.Colorers;

namespace TagsCloud.Cli.Options;

public class CliOptions
{
    [Option('i', "input", Required = true, HelpText = "Path to input file with words.")]
    public string InputFilePath { get; set; } = string.Empty;

    [Option('o', "output", Default = "cloud.png", HelpText = "Path to output image file (.png, .jpg, .jpeg, .bmp).")]
    public string OutputFilePath { get; set; } = "cloud.png";

    [Option('a', "algorithm", Default = "circular", HelpText = "Cloud layout algorithm.")]
    public string Algorithm { get; set; } = "circular";

    [Option("radius-step", Default = "0.5", HelpText = "Spiral radius step for circular layout.")]
    public string SpiralRadiusStep { get; set; } = "0.5";

    [Option("angle-step", Default = "0.05", HelpText = "Spiral angle step for circular layout.")]
    public string SpiralAngleStep { get; set; } = "0.05";

    [Option('f', "font", Default = "Arial", HelpText = "Font family name.")]
    public string FontFamily { get; set; } = "Arial";

    [Option("min-font", Default = "14", HelpText = "Minimum font size in pixels.")]
    public string MinFontSize { get; set; } = "14";

    [Option("max-font", Default = "64", HelpText = "Maximum font size in pixels.")]
    public string MaxFontSize { get; set; } = "64";

    [Option('w', "width", Default = 800, HelpText = "Image width in pixels.")]
    public int Width { get; set; } = 800;

    [Option("height", Default = 600, HelpText = "Image height in pixels.")]
    public int Height { get; set; } = 600;

    [Option("bg-color", Default = "White", HelpText = "Background color (name or hex, e.g. White or #FFFFFF).")]
    public string BackgroundColor { get; set; } = "White";

    [Option("fg-color", Default = "Black", HelpText = "Text color (name or hex, e.g. Black or #000000).")]
    public string ForegroundColor { get; set; } = "Black";

    [Option("coloring", Default = SingleColorWordColorer.StrategyName, HelpText = $"Word coloring strategy ({SingleColorWordColorer.StrategyName}, {FrequencyGradientWordColorer.StrategyName}, {RadialGradientWordColorer.StrategyName}, {PaletteWordColorer.StrategyName}).")]
    public string ColoringStrategy { get; set; } = SingleColorWordColorer.StrategyName;

    [Option("secondary-color", HelpText = "Secondary color for gradient coloring strategies (name or hex).")]
    public string? SecondaryColor { get; set; }

    [Option("palette", HelpText = "Comma-separated colors for palette coloring strategy (e.g. #264653,#2A9D8F,#E76F51).")]
    public string? Palette { get; set; }

    [Option("coloring-seed", HelpText = "Random seed for palette coloring strategy.")]
    public int? ColoringSeed { get; set; }

    [Option("padding", Default = 4, HelpText = "Padding around each word in pixels.")]
    public int WordPadding { get; set; } = 4;

    [Option("mode", Default = "lines", HelpText = "Word extraction mode.")]
    public string ExtractionMode { get; set; } = "lines";
}
