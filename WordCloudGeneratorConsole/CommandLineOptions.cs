using CommandLine;

namespace WordCloudGeneratorConsole
{
    public class CommandLineOptions
    {
        [Option('s', "source", Required = true, HelpText = "Path to input text file.")]
        public string SourcePath { get; set; }

        [Option('o', "output", Required = true, HelpText = "Path to output PNG file.")]
        public string OutputPath { get; set; }

        [Option('w', "width", Required = false, HelpText = "Image width in pixels. If omitted, auto-computed.")]
        public int? Width { get; set; }

        [Option('h', "height", Required = false, HelpText = "Image height in pixels. If omitted, auto-computed.")]
        public int? Height { get; set; }

        [Option('p', "padding", Required = false, Default = 30, HelpText = "Padding around the cloud.")]
        public int Padding { get; set; }

        [Option("center-x", Required = false, Default = 0f, HelpText = "X coordinate of the cloud center.")]
        public float CenterX { get; set; }

        [Option("center-y", Required = false, Default = 0f, HelpText = "Y coordinate of the cloud center.")]
        public float CenterY { get; set; }

        [Option("background", Required = false, Default = "white", HelpText = "Background color (name or #RRGGBB).")]
        public string BackgroundColor { get; set; }

        [Option("font-color", Required = false, Default = "black", HelpText = "Default font color (name or #RRGGBB).")]
        public string DefaultFontColor { get; set; }

        [Option("seed", Required = false, Default = 42, HelpText = "Color seed for deterministic coloring.")]
        public int ColorSeed { get; set; }

        [Option('f', "font", Required = false, Default = "Arial", HelpText = "Font family.")]
        public string FontFamily { get; set; }

        [Option("min-font", Required = false, Default = 10f, HelpText = "Minimum font size.")]
        public float MinFontSize { get; set; }

        [Option("max-font", Required = false, Default = 48f, HelpText = "Maximum font size.")]
        public float MaxFontSize { get; set; }

        [Option("stop-words", Required = false, HelpText = "Path to file with stop words (one per line).")]
        public string StopWordsPath { get; set; }
    }
}