using System.Drawing;
using System.Globalization;
using Autofac;
using CommandLine;
using TagsCloud.Cli.Options;
using TagsCloud.Core;
using TagsCloud.Core.DependencyInjection;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.Rendering.Colorers;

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
            var analysisSettings = new TextAnalysisSettings(options.InputFilePath, options.ExtractionMode);
            var generationSettings = CreateGenerationSettings(options);

            var builder = new ContainerBuilder();
            builder.RegisterModule<TagsCloudModule>();
            using var container = builder.Build();

            var textAnalyzer = container.Resolve<ITextAnalyzer>();
            var cloudGenerator = container.Resolve<ICloudGenerator>();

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

    private static CloudGenerationSettings CreateGenerationSettings(CliOptions options)
    {
        var radiusStep = ParseFloat(options.SpiralRadiusStep, "--radius-step");
        var angleStep = ParseDouble(options.SpiralAngleStep, "--angle-step");
        var minFontSize = ParseFloat(options.MinFontSize, "--min-font");
        var maxFontSize = ParseFloat(options.MaxFontSize, "--max-font");

        return new CloudGenerationSettings
        {
            Algorithm = options.Algorithm,
            AlgorithmParameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [CircularLayouterFactory.RadiusStepParameter] = radiusStep.ToString(CultureInfo.InvariantCulture),
                [CircularLayouterFactory.AngleStepParameter] = angleStep.ToString(CultureInfo.InvariantCulture)
            },
            FontFamily = options.FontFamily,
            MinFontSize = minFontSize,
            MaxFontSize = maxFontSize,
            ImageSize = new Size(options.Width, options.Height),
            BackgroundColor = ColorParser.Parse(options.BackgroundColor, nameof(options.BackgroundColor)),
            ForegroundColor = ColorParser.Parse(options.ForegroundColor, nameof(options.ForegroundColor)),
            ColoringStrategy = options.ColoringStrategy,
            ColoringParameters = CreateColoringParameters(options),
            OutputFormat = Path.GetExtension(options.OutputFilePath),
            WordPadding = options.WordPadding
        };
    }

    private static float ParseFloat(string rawValue, string optionName)
    {
        if (float.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            && float.IsFinite(value))
            return value;

        throw new ArgumentException(
            $"Option '{optionName}' has invalid value '{rawValue}'. Use '.' as the decimal separator (e.g. 0.05).");
    }

    private static double ParseDouble(string rawValue, string optionName)
    {
        if (double.TryParse(rawValue, NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
            && double.IsFinite(value))
            return value;

        throw new ArgumentException(
            $"Option '{optionName}' has invalid value '{rawValue}'. Use '.' as the decimal separator (e.g. 0.05).");
    }

    private static Dictionary<string, string> CreateColoringParameters(CliOptions options)
    {
        var parameters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        if (options.SecondaryColor is not null)
            parameters[FrequencyGradientWordColorer.SecondaryColorParameter] = options.SecondaryColor;

        if (options.Palette is not null)
            parameters[PaletteWordColorer.PaletteParameter] = options.Palette;

        if (options.ColoringSeed.HasValue)
            parameters[PaletteWordColorer.SeedParameter] = options.ColoringSeed.Value.ToString(CultureInfo.InvariantCulture);

        return parameters;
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
