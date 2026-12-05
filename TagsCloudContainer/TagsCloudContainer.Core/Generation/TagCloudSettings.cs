using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Generation;

public sealed record TagCloudSettings
{
    public static TagCloudSettings Default { get; } = new(
        PreprocessingSettings.Default,
        FontSettings.Default,
        LayoutSettings.Default,
        RenderSettings.Default);

    public PreprocessingSettings Preprocessing { get; }
    public FontSettings Font { get; }
    public LayoutSettings Layout { get; }
    public RenderSettings Render { get; }

    public TagCloudSettings(PreprocessingSettings preprocessing, FontSettings font, LayoutSettings layout,
        RenderSettings render)
    {
        ArgumentNullException.ThrowIfNull(preprocessing);
        ArgumentNullException.ThrowIfNull(font);
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(render);

        Preprocessing = preprocessing;
        Font = font;
        Layout = layout;
        Render = render;
    }
}
