using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Tags;
using Zenject;

namespace TagsCloudContainer.Core.Installers;

public sealed class LayoutInstaller : Installer<LayoutInstaller>
{
    public override void InstallBindings()
    {
        Container
            .Bind<ICloudLayouterFactory>()
            .To<CircularCloudLayouterFactory>()
            .AsSingle();
        Container
            .Bind<CloudLayouterFactorySelector>()
            .AsSingle();

        Container
            .Bind<IFontSizeCalculator>()
            .To<LinearFontSizeCalculator>()
            .AsSingle();
        Container
            .Bind<IWordMeasurer>()
            .To<GraphicsWordMeasurer>()
            .AsSingle();
        Container
            .Bind<TagsBuilder>()
            .AsSingle();
    }
}
