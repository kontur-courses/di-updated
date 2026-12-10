using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Tags;
using Zenject;

namespace TagsCloudContainer.Core.Installers;

public sealed class LayoutInstaller : Installer<LayoutInstaller>
{
    public override void InstallBindings()
    {
        BindCircularCloudLayouterFactory();
        BindRowsCloudLayouterFactory();
        BindCloudLayouterFactorySelector();
        BindFontSizeCalculator();
        BindWordMeasurer();
        BindTagsBuilder();
    }

    private void BindCircularCloudLayouterFactory()
    {
        Container
            .Bind<ICloudLayouterFactory>()
            .To<CircularCloudLayouterFactory>()
            .AsSingle();
    }

    
    private void BindRowsCloudLayouterFactory()
    {
        Container
            .Bind<ICloudLayouterFactory>()
            .To<RowsCloudLayouterFactory>()
            .AsSingle();
    }

    private void BindCloudLayouterFactorySelector()
    {
        Container
            .Bind<CloudLayouterFactorySelector>()
            .AsSingle();
    }

    private void BindFontSizeCalculator()
    {
        Container
            .Bind<IFontSizeCalculator>()
            .To<LinearFontSizeCalculator>()
            .AsSingle();
    }

    private void BindWordMeasurer()
    {
        Container
            .Bind<IWordMeasurer>()
            .To<GraphicsWordMeasurer>()
            .AsSingle();
    }

    private void BindTagsBuilder()
    {
        Container
            .Bind<TagsBuilder>()
            .AsSingle();
    }
}
