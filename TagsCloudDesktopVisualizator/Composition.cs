using Pure.DI;
using System.Diagnostics;
using TagsCloudContainer;
using TagsCloudDesktopVisualizator.Controller;
using TagsCloudDesktopVisualizator.Model;
using TagsCloudDesktopVisualizator.Model.Abstractions;
using TagsCloudDesktopVisualizator.View;
using TagsCloudDesktopVisualizator.View.Abstractions;

namespace TagsCloudDesktopVisualizator;

partial class Composition : CompositionBase
{
    [Conditional("DI")]
    static void Setup() => DI.Setup(nameof(Composition))
        .DependsOn("TagsCloudContainer.CompositionBase")
        .Bind<ITagCloudView>().As(Lifetime.Singleton).To<Form1>()
        .Bind<TagCloudController>().To<TagCloudController>()
        .Bind<ITagCloudModel>().To<TagCloudModel>()
        .Root<TagCloudApplication>("App");
}
