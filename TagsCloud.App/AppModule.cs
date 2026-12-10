using Autofac;
using TagsCloud.Rendering;
using TagsCloud.Text;

namespace TagsCloud.App;

public class AppModule(AppSettings settings) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterModule(new TextModule(settings.AllowedWordClasses.ToHashSet()));
        builder.RegisterModule(new RenderingModule(settings.ColorScheme, settings.TagColor));

        builder.RegisterInstance(new ImageSettings(
            settings.ImagePadding,
            settings.Background));

        builder.RegisterInstance(new FontSettings(
            settings.Font,
            settings.MinFontSize,
            settings.MaxFontSize));

        builder.RegisterType<TagLayouterBuilder>();
        builder.RegisterType<TagCloudGenerator>();
    }
}
