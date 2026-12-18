using System.Drawing;
using TagsCloudVisualization.Layout.Interfaces;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Render;
using TagsCloudVisualization.Render.Interfaces;
using TagsCloudVisualization.Words;

namespace TagsCloudVisualization;

public class TagsCloudGenerator
{
    private readonly FrequencyCounter frequencyCounter;
    private readonly ISizeCalculator sizeCalculator;
    private readonly ILayout layout;
    private readonly IRenderer renderer;
    private readonly IColorScheme colorScheme;
    private readonly IImageFormat imageFormat;

    public TagsCloudGenerator(
        FrequencyCounter frequencyCounter,
        ISizeCalculator sizeCalculator,
        ILayout layout,
        IRenderer renderer,
        IColorScheme colorScheme,
        IImageFormat imageFormat)
    {
        this.frequencyCounter = frequencyCounter ?? throw new ArgumentNullException(nameof(frequencyCounter));
        this.sizeCalculator = sizeCalculator ?? throw new ArgumentNullException(nameof(sizeCalculator));
        this.layout = layout ?? throw new ArgumentNullException(nameof(layout));
        this.renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
        this.colorScheme = colorScheme ?? throw new ArgumentNullException(nameof(colorScheme));
        this.imageFormat = imageFormat ?? throw new ArgumentNullException(nameof(imageFormat));
    }

    public void Generate(Settings settings)
    {
        var frequencies = frequencyCounter.Count(settings.InputPath);

        var words = sizeCalculator.Calculate(
            frequencies,
            settings.FontFamily,
            settings.MinFontSize,
            settings.MaxFontSize);

        var center = new Point(settings.ImageSize.Width / 2, settings.ImageSize.Height / 2);
        var placed = layout.Arrange(words, new LayoutOptions(center, settings.Indent));

        renderer.Render(
            placed,
            colorScheme,
            settings.ImageSize,
            settings.BackgroundColor,
            settings.FontFamily,
            imageFormat,
            settings.OutputPath);
    }
}