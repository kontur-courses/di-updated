using Autofac;
using CommandLine;
using TagsCloudVisualization;

namespace TagsCloud
{
    internal static class Program
    {
        private static int Main(string[] args) =>
            Parser.Default.ParseArguments<Options>(args)
                .MapResult(Run, _ => 1);

        private static int Run(Options options)
        {
            try
            {
                var settings = options.ToSettings();

                var builder = new ContainerBuilder();
                builder.RegisterModule(new TagsCloudModule(settings));
                using var container = builder.Build();

                container.Resolve<TagsCloudGenerator>().Generate();

                Console.WriteLine($"Облако слов сохранено: {Path.GetFullPath(settings.OutputPath)}");
                return 0;
            }
            catch (Exception exception)
            {
                Console.Error.WriteLine($"Ошибка: {exception.GetBaseException().Message}");
                return 1;
            }
        }
    }
}
