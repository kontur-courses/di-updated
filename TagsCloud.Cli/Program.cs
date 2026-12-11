using Autofac;
using TagsCloud.App;
using TagsCloud.Cli;
using TagsCloud.Core;
using TagsCloud.Rendering;
using TagsCloud.Text;

return CliCommand.Invoke(args, Generate);

static void Generate(FileInfo input, FileInfo output, AppSettings settings)
{
    var builder = new ContainerBuilder();

    builder.RegisterModule(new CoreModule(settings.CloudShape, settings.Compact));
    builder.RegisterModule(new TextModule(settings.AllowedWordClasses.ToHashSet()));
    builder.RegisterModule(new RenderingModule(settings.ColorScheme, settings.TagColor));
    builder.RegisterModule(new AppModule(settings));

    using var container = builder.Build();
    using var image = container.Resolve<TagCloudGenerator>().Generate(input.FullName);

    output.Directory?.Create();
    container.Resolve<ImageSaver>().Save(image, output.FullName);

    Console.WriteLine(output.FullName);
}
