using SixLabors.ImageSharp;
using Autofac;
using TagsCloud.Core.Compact;
using TagsCloud.Core.Layout;
using TagsCloud.Core.PlacementPointSource;

namespace TagsCloud.Core;

public class CoreModule(string cloudShape, bool compact) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(_ => Point.Empty);

        builder.RegisterType<GalaxySpiral>()
            .Keyed<IPlacementPointSource>("galaxy");

        builder.RegisterType<HeartSpiral>()
            .Keyed<IPlacementPointSource>("heart");

        builder.RegisterType<RectangularSpiral>()
            .Keyed<IPlacementPointSource>("rectangular");

        builder.RegisterType<RoundSpiral>()
            .Keyed<IPlacementPointSource>("round");

        builder.Register(c => c.ResolveKeyed<IPlacementPointSource>(cloudShape));

        builder.RegisterType<NoRectangleCompactor>().Keyed<IRectangleCompactor>(false);
        builder.RegisterType<RectangleCompactor>().Keyed<IRectangleCompactor>(true);

        builder.Register(c => c.ResolveKeyed<IRectangleCompactor>(compact));

        builder.RegisterType<CloudLayouter>();
    }
}
