using Autofac;
using CommandLine;
using SixLabors.ImageSharp;
using WordCloudGenerator;
using WordCloudGenerator.Building;
using WordCloudGenerator.Building.Interfaces;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Rendering.Interfaces;
using WordCloudGenerator.Words;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGeneratorConsole
{
    public class Program
    {
        public static int Main(string[] args)
        {
            try
            {
                return Parser.Default.ParseArguments<CommandLineOptions>(args)
                    .MapResult(
                        options => Run(options),
                        _ => 2);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return 1;
            }
        }

        private static int Run(CommandLineOptions options)
        {
            var backgroundColor = ParseColor(options.BackgroundColor);
            var defaultFontColor = ParseColor(options.DefaultFontColor);

            var builder = new ContainerBuilder();
            builder.RegisterModule<WordCloudModule>();

            if (!string.IsNullOrWhiteSpace(options.StopWordsPath))
            {
                if (!File.Exists(options.StopWordsPath))
                    throw new FileNotFoundException(
                        $"Stop words file not found: {options.StopWordsPath}");

                var stopWords = File.ReadAllLines(options.StopWordsPath);
                builder.Register(_ => new BoringWordsFilter(stopWords))
                    .As<IWordFilter>()
                    .SingleInstance();
            }

            using var container = builder.Build();

            var tagCloudBuilder = container.Resolve<IWordCloudBuilder>();
            var renderer = container.Resolve<IWordCloudRenderer>();

            var settings = new WordCloudSettings
            {
                SourcePath = options.SourcePath,
                OutputPath = options.OutputPath,
                Center = new PointF(options.CenterX, options.CenterY),
                Render = new WordCloudRenderSettings
                {
                    ImageWidth = options.Width,
                    ImageHeight = options.Height,
                    Padding = options.Padding,
                    BackgroundColor = backgroundColor,
                    ColorSeed = options.ColorSeed,
                    Font = new FontSettings
                    {
                        Family = options.FontFamily,
                        MinSize = options.MinFontSize,
                        MaxSize = options.MaxFontSize,
                        DefaultColor = defaultFontColor,
                    },
                },
            };

            var layouts = tagCloudBuilder.Build(settings);
            renderer.Render(layouts, settings.Render, settings.OutputPath);

            Console.WriteLine($"Saved to: {settings.OutputPath}");

            return 0;
        }

        private static Color ParseColor(string value)
        {
            if (!Color.TryParse(value, out var color))
                throw new ArgumentException(
                    $"Invalid color '{value}' for option. Use a color name or #RRGGBB.");

            return color;
        }
    }
}