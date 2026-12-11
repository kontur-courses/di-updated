using System.Drawing;
using TagsCloudContainer.Core.Generation;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.ConsoleClient;

public sealed class OptionsConverter(TextReaderSelector textReaderSelector)
{
    public TagCloudRequest Convert(Options options)
    {
        ArgumentNullException.ThrowIfNull(options);

        var settings = new TagCloudSettings(
            CreatePreprocessingSettings(options),
            CreateFontSettings(options),
            CreateLayoutSettings(options),
            CreateRenderSettings(options));
        
        return new TagCloudRequest(options.InputPath, options.OutputPath, settings);
    }

    private PreprocessingSettings CreatePreprocessingSettings(Options options)
    {
        var defaults = PreprocessingSettings.Default;
        var maxWordsCount = options.MaxWordsCount ?? defaults.MaxWordsCount;
        if (options.ExcludedWordsPath is null)
            return new PreprocessingSettings(defaults.ExcludedWords, maxWordsCount);

        var excludedWords = textReaderSelector
            .Select(options.ExcludedWordsPath)
            .ReadWords(options.ExcludedWordsPath)
            .Select(word => word.Trim())
            .Where(word => word.Length > 1);
        
        return new PreprocessingSettings(excludedWords, maxWordsCount);
    }

    private static FontSettings CreateFontSettings(Options options)
    {
        var defaults = FontSettings.Default;
        
        return new FontSettings(
            options.FontFamilyName ?? defaults.FamilyName,
            options.MinFontSize ?? defaults.MinSize,
            options.MaxFontSize ?? defaults.MaxSize,
            options.FontScaleName ?? defaults.ScaleName);
    }

    private static LayoutSettings CreateLayoutSettings(Options options)
    {
        var defaults = LayoutSettings.Default;
        
        return new LayoutSettings(
            options.LayoutAlgorithmName ?? defaults.AlgorithmName,
            options.DistanceBetweenTurns ?? defaults.DistanceBetweenTurns,
            options.AngleStepRadians ?? defaults.AngleStepRadians,
            options.RowWidth ?? defaults.RowWidth);
    }

    private static RenderSettings CreateRenderSettings(Options options)
    {
        var defaults = RenderSettings.Default;
        
        var imageSize = new Size(
            options.ImageWidth ?? defaults.ImageSize.Width,
            options.ImageHeight ?? defaults.ImageSize.Height);
        
        var backgroundColor = defaults.BackgroundColor;
        if (options.BackgroundColorName is not null)
            backgroundColor = ParseColor(options.BackgroundColorName);
        var palette = options.ColorNames
            .Select(ParseColor)
            .ToList();
        
        if (palette.Count == 0)
            palette = defaults.Palette.ToList();

        return new RenderSettings(imageSize, backgroundColor, palette,
            options.ColorSchemeName ?? defaults.ColorSchemeName);
    }

    private static Color ParseColor(string colorName)
    {
        var color = Color.FromName(colorName.Trim());
        return !color.IsKnownColor 
            ? throw new ArgumentException($"Unknown color '{colorName}'") 
            : color;
    }
}
