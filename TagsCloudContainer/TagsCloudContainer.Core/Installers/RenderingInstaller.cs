using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Saving;
using Zenject;

namespace TagsCloudContainer.Core.Installers;

public sealed class RenderingInstaller : Installer<RenderingInstaller>
{
    public override void InstallBindings()
    {
        Container
            .Bind<IColorScheme>()
            .To<CyclicColorScheme>()
            .AsSingle();
        Container
            .Bind<ColorSchemeSelector>()
            .AsSingle();
        Container
            .Bind<ICloudRenderer>()
            .To<BitmapCloudRenderer>()
            .AsSingle();

        Container
            .Bind<IImageSaver>()
            .To<PngImageSaver>()
            .AsSingle();
        Container
            .Bind<ImageSaverSelector>()
            .AsSingle();
    }
}
