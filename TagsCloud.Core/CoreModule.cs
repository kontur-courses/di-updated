using SixLabors.ImageSharp;
using Autofac;
using TagsCloud.Core.Compact;
using TagsCloud.Core.Layout;
using TagsCloud.Core.PlacementPointSource;

namespace TagsCloud.Core;

public class CoreModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register(_ => Point.Empty);
        builder.RegisterType<ArchimedeanSpiral>().As<IPlacementPointSource>();
        builder.RegisterType<RectangleCompactor>().As<IRectangleCompactor>();
        builder.RegisterType<CloudLayouter>();
    }
}
