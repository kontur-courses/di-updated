using System.Drawing;
using Autofac;
using CommandLine;
using CommandLine.Text;
using FractalPainting;
using FractalPainting.Infrastructure;

namespace di.Cli;

public static class Program
{
    public static int Main(string[] args)
    {
        using var parser = new Parser(settings => { settings.HelpWriter = null; });

        var result = parser.ParseArguments<CommandLineOptions>(args);

        return result.MapResult(
            Run,
            errors =>
            {
                var helpText = HelpText.AutoBuild(result);

                if (errors.All(error =>
                        error is HelpRequestedError or VersionRequestedError))
                {
                    Console.WriteLine(helpText);
                    return 0;
                }

                Console.Error.WriteLine(helpText);
                return 1;
            });
    }

    private static int Run(CommandLineOptions options)
    {
        var config = new WordCloudDrawingConfig(
            options.MinWordSizePt,
            options.MaxWordSizePt,
            new Size(options.Width, options.Height),
            ColorTranslator.FromHtml(options.FontColor),
            ColorTranslator.FromHtml(options.BackgroundColor),
            options.FontFamily,
            options.Spacing);

        var builder = new ContainerBuilder();
        builder.RegisterModule<AppModule>();

        using var container = builder.Build();

        var generator = container.Resolve<WordCloudGenerator>();

        generator.DrawInFile(
            options.InputPath,
            options.OutputPath,
            config);
        return 0;
    }
}