using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Saving;
using Zenject;

namespace TagsCloudContainer.Core.Installers;

public sealed class RenderingInstaller : Installer<RenderingInstaller>
{
    public override void InstallBindings()
    {
        BindCyclicColorScheme();
        BindColorSchemeSelector();
        BindCloudRenderer();
        BindPngImageSaver();
        BindImageSaverSelector();
    }

    private void BindCyclicColorScheme()
    {
        Container
            .Bind<IColorScheme>()
            .To<CyclicColorScheme>()
            .AsSingle();
    }

    private void BindColorSchemeSelector()
    {
        Container
            .Bind<ColorSchemeSelector>()
            .AsSingle();
    }

    private void BindCloudRenderer()
    {
        Container
            .Bind<ICloudRenderer>()
            .To<BitmapCloudRenderer>()
            .AsSingle();
    }

    private void BindPngImageSaver()
    {
        Container
            .Bind<IImageSaver>()
            .To<PngImageSaver>()
            .AsSingle();
    }

    private void BindImageSaverSelector()
    {
        Container
            .Bind<ImageSaverSelector>()
            .AsSingle();
    }
}
