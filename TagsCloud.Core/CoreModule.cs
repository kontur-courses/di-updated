using SixLabors.ImageSharp;
using Autofac;
using TagsCloud.Core.Compact;
using TagsCloud.Core.Layout;
using TagsCloud.Core.PlacementPointSource;

namespace TagsCloud.Core;

public class CoreModule(string cloudShape, bool compact) : Module
{
    public const string DefaultShape = "round";

    private static readonly Dictionary<string, Type> Shapes = new()
    {
        [DefaultShape] = typeof(RoundSpiral),
        ["galaxy"] = typeof(GalaxySpiral),
        ["rectangular"] = typeof(RectangularSpiral),
        ["heart"] = typeof(HeartSpiral),
    };

    public static IEnumerable<string> ShapeNames => Shapes.Keys;

    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(_ => Point.Empty);

        foreach (var (name, type) in Shapes)
            builder.RegisterType(type).Keyed<IPlacementPointSource>(name);

        builder.Register(c => c.ResolveKeyed<IPlacementPointSource>(cloudShape));

        builder.RegisterType<NoRectangleCompactor>().Keyed<IRectangleCompactor>(false);
        builder.RegisterType<RectangleCompactor>().Keyed<IRectangleCompactor>(true);

        builder.Register(c => c.ResolveKeyed<IRectangleCompactor>(compact));

        builder.RegisterType<CloudLayouter>();
    }
}
