using Autofac;
using SixLabors.ImageSharp;
using TagsCloud.Rendering.Coloring;
using TagsCloud.Rendering.ImageSaving;

namespace TagsCloud.Rendering;

public class RenderingModule(string colorScheme, Color tagColor) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<FontSizeCalculator>();
        builder.RegisterType<TagSizeMeasurer>();
        builder.RegisterType<CloudRenderer>();
        builder.RegisterType<ImageSaver>().As<IImageSaver>();

        builder.RegisterType<SingleColorScheme>()
            .Keyed<IColorScheme>("single");

        builder.RegisterType<RandomColorScheme>()
            .Keyed<IColorScheme>("random");

        builder.RegisterType<ShadeColorScheme>()
            .Keyed<IColorScheme>("shade");

        builder.RegisterInstance(Random.Shared);

        builder.Register(c => c.ResolveKeyed<IColorScheme>(
            colorScheme, new TypedParameter(typeof(Color), tagColor)));
    }
}
