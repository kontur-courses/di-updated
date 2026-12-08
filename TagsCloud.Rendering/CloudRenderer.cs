using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Rendering;

public class CloudRenderer(
    ImageSettings imageSettings,
    FontSettings fontSettings,
    IColorSheme colorScheme)
{
    public Image<Rgba32> Render(IReadOnlyList<Tag> tags)
    {
        if (tags is null || tags.Count == 0)
            return GetNoTagsImage();

        var minX = tags.Min(r => r.Bounds.Left);
        var minY = tags.Min(r => r.Bounds.Top);

        var width = tags.Max(r => r.Bounds.Right) - minX + imageSettings.Padding * 2;
        var height = tags.Max(r => r.Bounds.Bottom) - minY + imageSettings.Padding * 2;

        var image = new Image<Rgba32>(width, height, imageSettings.Background.ToPixel<Rgba32>());

        var family = SystemFonts.Get(fontSettings.Family);
        image.Mutate(ctx => ctx.Paint(canvas =>
        {
            for (var i = 0; i < tags.Count; i++)
            {
                var tag = tags[i];
                var options = new RichTextOptions(family.CreateFont(tag.FontSize))
                {
                    Origin = new PointF(
                        tag.Bounds.Left - minX + imageSettings.Padding,
                        tag.Bounds.Top - minY + imageSettings.Padding)
                };

                var color = colorScheme.GetColor(tag, i);

                canvas.DrawText(options, tag.Word, Brushes.Solid(color), pen: null);
            }
        }));

        return image;
    }

    private static Image<Rgba32> GetNoTagsImage()
    {
        const string text = "No tags";
        const int padding = 20;

        var font = SystemFonts.CreateFont("Arial", 24);
        var options = new RichTextOptions(font);

        var bounds = TextMeasurer.MeasureBounds(text, options);

        var width = (int)Math.Ceiling(bounds.Width) + padding * 2;
        var height = (int)Math.Ceiling(bounds.Height) + padding * 2;

        var image = new Image<Rgba32>(
            width,
            height,
            Color.White.ToPixel<Rgba32>());

        options.Origin = new PointF(
            padding - bounds.X,
            padding - bounds.Y);

        image.Mutate(context => context.Paint(canvas =>
        {
            canvas.DrawText(
                options,
                text,
                Brushes.Solid(Color.Black),
                pen: null);
        }));

        return image;
    }
}
