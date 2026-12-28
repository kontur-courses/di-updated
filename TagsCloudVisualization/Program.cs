using System.Drawing;
using System.Text.Json;
using Autofac;
using SkiaSharp;
using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Drawing;
using TagsCloudVisualization.Interfaces;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Text;

namespace TagsCloudVisualization;

/// <summary>
/// Консольный клиент генератора
/// </summary>
public static class Program
{
    /// <summary>
    /// Без аргументов берём настройки из папки проекта
    /// </summary>
    public static int Main(string[] args)
    {
        try
        {
            var path = Path.GetFullPath(args.FirstOrDefault() ?? FindSettingsPath());
            var config = JsonSerializer.Deserialize<CloudConfig>(File.ReadAllText(path))
                ?? throw new InvalidDataException("В файле нет настроек облака.");

            using var container = CreateContainer();
            var directory = Path.GetDirectoryName(path)!;
            var input = Path.GetFullPath(config.InputFile, directory);
            var extension = Path.GetExtension(input).ToLowerInvariant();
            var createReader = container.ResolveKeyed<Func<string, IWordReader>>(extension);
            container.Resolve<CloudGenerator>().Generate(createReader(input), config, directory);
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception.Message);
            return 1;
        }
    }

    /// <summary>
    /// Ищет настройки рядом с файлом проекта, а для отдельной сборки берёт копию рядом с программой
    /// </summary>
    private static string FindSettingsPath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "TagsCloudVisualization.csproj")))
            {
                return Path.Combine(directory.FullName, "appsettings.json");
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    }

    /// <summary>
    /// Собирает зависимости генератора и связывает расширения файлов с их форматами
    /// </summary>
    public static IContainer CreateContainer()
    {
        var builder = new ContainerBuilder();
        builder.RegisterType<LineReader>().Keyed<IWordReader>(".txt");
        builder.RegisterType<WordFilter>().As<IWordProcessor>();
        builder.RegisterType<LowerCaseProcessor>().As<IWordProcessor>();
        builder.RegisterType<WordCounter>();
        builder.Register(_ => new CircularCloudLayouter(Point.Empty)).Keyed<ICloudLayouter>("spiral");
        builder.RegisterType<Palette>().As<IWordColor>();
        builder.RegisterType<CloudImage>();
        builder.Register(_ => SKEncodedImageFormat.Png).Keyed<SKEncodedImageFormat>(".png");
        builder.Register(_ => SKEncodedImageFormat.Jpeg).Keyed<SKEncodedImageFormat>(".jpg")
            .Keyed<SKEncodedImageFormat>(".jpeg");
        builder.RegisterType<CloudGenerator>();
        return builder.Build();
    }
}