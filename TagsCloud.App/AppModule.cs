using Autofac;

namespace TagsCloud.App;

public class AppModule(AppSettings settings) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterInstance(settings.Image);
        builder.RegisterInstance(settings.Font);

        builder.RegisterType<TagLayouterBuilder>();
        builder.RegisterType<TagCloudGenerator>();
    }
}
