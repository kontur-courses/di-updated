using System.CommandLine;
using System.CommandLine.Parsing;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.Versioning;
using TagsCloudConsoleVisualizator;
using TagsCloudContainer;
using TagsCloudContainer.Models;

[SupportedOSPlatform("windows")]
class Program
{
    static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;
        var root = CreateRootCommand();
        return root.Parse(args).Invoke();
    }

    private static RootCommand CreateRootCommand()
    {
        var inputArgument = CreateArgument<string>("input", "Путь к входному файлу со словами.");
        var outputArgument = CreateArgument<string>("output", "Путь для сохранения картинки");

        var fontOption = CreateOption("font", "Семейство шрифта для облака тегов. По умолчанию: Arial", "Arial");
        var minFontSizeOption = CreateOption("minfontsize", "Минимальный размер шрифта для слов. По умолчанию: 8", 8);
        var maxFontSizeOption = CreateOption("maxfontsize", "Максимальный размер шрифта для слов. По умолчанию: 60", 60);
        var widthOption = CreateOption("width", "Ширина итогового изображения в пикселях. По умолчанию: 1000", 1000);
        var heightOption = CreateOption("height", "Высота итогового изображения в пикселях. По умолчанию: 1000", 1000);
        var textColorOption = CreateOption("textcolor", "Цвет текста (имя или #RRGGBB). По умолчанию: Black(#000000)", Color.Black, result => ParseColor(result, Color.Black));
        var spiralStepOption = CreateOption("spiralstep", "Шаг спирали для размещения слов. По умолчанию: 0.5", 0.5);
        var radiusOffsetOption = CreateOption("radiusoffset", "Смещение радиуса для размещения слов. По умолчанию: 3.0", 3.0);
        var indentOption = CreateOption("indent", "Отступ между словами в пикселях. По умолчанию: 5", 5);
        var bgColorOption = CreateOption("bgcolor", "Цвет фона (имя или #RRGGBB). По умолчанию: White(#FFFFFF)", Color.White, result => ParseColor(result, Color.White));
        var outputFormatOption = CreateOption("outputformat", "Формат выходного изображения. По умолчанию: png", ImageFormat.Png, result => ParseImageFormat(result, ImageFormat.Png));
        var outputFileNameOption = CreateOption("outputfilename", "Имя выходного файла без расширения. По умолчанию: output", "output");

        var root = new RootCommand("Генератор облака тегов.");
        root.Arguments.Add(inputArgument);
        root.Arguments.Add(outputArgument);

        root.Options.Add(fontOption);
        root.Options.Add(minFontSizeOption);
        root.Options.Add(maxFontSizeOption);
        root.Options.Add(widthOption);
        root.Options.Add(heightOption);
        root.Options.Add(textColorOption);
        root.Options.Add(spiralStepOption);
        root.Options.Add(radiusOffsetOption);
        root.Options.Add(indentOption);
        root.Options.Add(bgColorOption);
        root.Options.Add(outputFormatOption);
        root.Options.Add(outputFileNameOption);

        root.SetAction(parseResult =>
        {
            var input = parseResult.GetValue(inputArgument);
            var output = parseResult.GetValue(outputArgument);
            var font = parseResult.GetValue(fontOption);
            var minFontSize = parseResult.GetValue(minFontSizeOption);
            var maxFontSize = parseResult.GetValue(maxFontSizeOption);
            if (minFontSize <= 0 || maxFontSize <= 0 || minFontSize > maxFontSize)
            {
                throw new ArgumentException("Некоректный размер шрифтов");
            }
            var width = parseResult.GetValue(widthOption);
            var height = parseResult.GetValue(heightOption);
            var imageFormat = parseResult.GetValue(outputFormatOption);
            var textColor = parseResult.GetValue(textColorOption);
            var spiralStep = parseResult.GetValue(spiralStepOption);
            var radiusOffset = parseResult.GetValue(radiusOffsetOption);
            var indent = parseResult.GetValue(indentOption);
            var bgColor = parseResult.GetValue(bgColorOption);
            var outputFileName = parseResult.GetValue(outputFileNameOption);
            var settings = new TagCloudSettings
            {
                FontFamily = font,
                MinFontSize = minFontSize,
                MaxFontSize = maxFontSize,
                ImageWidth = width,
                ImageHeight = height,
                ImageFormat = imageFormat,
                BackgroundColor = bgColor,
                TextColor = textColor,
                SpiralStep = spiralStep,
                RadiusOffset = radiusOffset,
                Indent = indent,
                OutputFileName = outputFileName
            };

            using var composition = new Composition();
            var app = composition.App;
            app.Run(input, output, settings);
        });

        return root;
    }

    private static Option<T> CreateOption<T>(string name, string description, T defaultValue, Func<ArgumentResult, T>? customParser = null)
    {
        var option = new Option<T>($"--{name}")
        {
            Description = description,
            DefaultValueFactory = _ => defaultValue
        };
        if (customParser != null)
            option.CustomParser = customParser;
        return option;
    }

    private static Argument<T> CreateArgument<T>(string name, string description)
    {
        return new Argument<T>(name)
        {
            Description = description,
        };
    }

    private static Color ParseColor(ArgumentResult result, Color defaultColor)
    {
        var value = result.Tokens.SingleOrDefault()?.Value;
        if (value == null)
            return defaultColor;
        try
        {
            return ColorTranslator.FromHtml(value);
        }
        catch
        {
            throw new ArgumentException($"Неверный формат цвета: {value}");
        }
    }

    private static ImageFormat ParseImageFormat(ArgumentResult result, ImageFormat defaultFormat)
    {
        var value = result.Tokens.SingleOrDefault()?.Value;
        if (value == null)
            return defaultFormat;
        if (ImageFormatParser.TryParse(value, out var format))
            return format;
        throw new ArgumentException($"Неверный формат изображения: {value}. Допустимые значения: {ImageFormatParser.GetSupportedFormats()}");
    }
}