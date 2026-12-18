using Autofac;

namespace TagsCloudVisualization;

public static class Program
{
    public static void Main()
    {
        var settings = new ConsoleClient().GetSettings();

        using var container = ContainerConfigurator.Build();
        container.Resolve<TagsCloudGenerator>().Generate(settings);
    }
}