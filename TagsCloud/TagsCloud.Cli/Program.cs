using System.Drawing;
using System.Globalization;
using Autofac;
using CommandLine;
using TagsCloud.Cli.Options;
using TagsCloud.Core;
using TagsCloud.Core.DependencyInjection;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;

namespace TagsCloud.Cli;

public class Program
{
    public static int Main(string[] args)
    {
        return Parser.Default.ParseArguments<CliOptions>(args)
            .MapResult(
                Run,
                _ => 1);
    }

    private static int Run(CliOptions options)
    {
        try
        {
            var builder = new ContainerBuilder();
            builder.RegisterModule<TagsCloudModule>();
            using var container = builder.Build();

            var textAnalyzer = container.Resolve<ITextAnalyzer>();
            var cloudGenerator = container.Resolve<ICloudGenerator>();

            var analysisSettings = new TextAnalysisSettings(options.InputFilePath, options.ExtractionMode);
            var generationSettings = CreateGenerationSettings(options);

            var words = textAnalyzer.Analyze(analysisSettings);
            var imageBytes = cloudGenerator.Generate(words, generationSettings);

            SaveOutputFile(options.OutputFilePath, imageBytes);
            Console.WriteLine($"Tag cloud saved to '{options.OutputFilePath}'.");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static CloudGenerationSettings CreateGenerationSettings(CliOptions options) =>
        new()
        {
            Algorithm = options.Algorithm,
            AlgorithmParameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [CircularLayouterFactory.RadiusStepParameter] = options.SpiralRadiusStep.ToString(CultureInfo.InvariantCulture),
                [CircularLayouterFactory.AngleStepParameter] = options.SpiralAngleStep.ToString(CultureInfo.InvariantCulture)
            },
            FontFamily = options.FontFamily,
            MinFontSize = options.MinFontSize,
            MaxFontSize = options.MaxFontSize,
            ImageSize = new Size(options.Width, options.Height),
            BackgroundColor = ParseColor(options.BackgroundColor, nameof(options.BackgroundColor)),
            ForegroundColor = ParseColor(options.ForegroundColor, nameof(options.ForegroundColor)),
            ColoringStrategy = options.ColoringStrategy,
            OutputFormat = Path.GetExtension(options.OutputFilePath),
            WordPadding = options.WordPadding
        };

    private static Color ParseColor(string value, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);

        var color = ColorTranslator.FromHtml(value.Trim());
        if (color.IsEmpty)
            throw new ArgumentException($"Invalid color '{value}'.", paramName);

        return color;
    }

    private static void SaveOutputFile(string outputFilePath, byte[] imageBytes)
    {
        var fullPath = Path.GetFullPath(outputFilePath);
        var directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        File.WriteAllBytes(fullPath, imageBytes);
    }
}
