using Autofac;
using SixLabors.ImageSharp;
using TagsCloud.Rendering.Coloring;

namespace TagsCloud.Rendering;

public class RenderingModule(string colorScheme, Color tagColor) : Module
{
    public const string DefaultScheme = "single";

    private static readonly Dictionary<string, Type> Schemes = new()
    {
        [DefaultScheme] = typeof(SingleColorScheme),
        ["random"] = typeof(RandomColorScheme),
        ["shade"] = typeof(ShadeColorScheme),
    };

    public static IEnumerable<string> SchemeNames => Schemes.Keys;

    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<FontSizeCalculator>();
        builder.RegisterType<TagSizeMeasurer>();
        builder.RegisterType<CloudRenderer>();
        builder.RegisterType<ImageSaver>();

        foreach (var (name, type) in Schemes)
            builder.RegisterType(type).Keyed<IColorScheme>(name);

        builder.RegisterInstance(Random.Shared);

        builder.Register(c => c.ResolveKeyed<IColorScheme>(
            colorScheme, new TypedParameter(typeof(Color), tagColor)));
    }
}
