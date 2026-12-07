using System.CommandLine;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using TagsCloudConsoleVisualizator;
using TagsCloudContainer;
using TagsCloudContainer.Models;

[SupportedOSPlatform("windows")]
class Program
{
    static int Main(string[] args)
    {
        var root = CreateRootCommand();
        return root.Parse(args).Invoke();
    }

    private static RootCommand CreateRootCommand()
    {
        var inputArgument = new Argument<string>("input")
        {
            Description = "Путь к входному файлу со словами."
        };
        var outputArgument = new Argument<string>("output")
        {
            Description = "Путь для сохранения картинки"
        };

        var fontOption = new Option<string>("--font")
        {
            Description = "Семейство шрифта для облака тегов. По умолчанию: Arial",
            DefaultValueFactory = _ => "Arial"
        };
        var minFontSizeOption = new Option<int>("--minfontsize")
        {
            Description = "Минимальный размер шрифта для слов. По умолчанию: 8",
            DefaultValueFactory = _ => 8
        };
        var maxFontSizeOption = new Option<int>("--maxfontsize")
        {
            Description = "Максимальный размер шрифта для слов. По умолчанию: 60",
            DefaultValueFactory = _ => 60
        };
        var widthOption = new Option<int>("--width")
        {
            Description = "Ширина итогового изображения в пикселях. По умолчанию: 1000",
            DefaultValueFactory = _ => 1000
        };
        var heightOption = new Option<int>("--height")
        {
            Description = "Высота итогового изображения в пикселях. По умолчанию: 1000",
            DefaultValueFactory = _ => 1000
        };
        var textColorOption = new Option<Color>("--textcolor")
        {
            Description = "Цвет текста (имя или #RRGGBB). По умолчанию: Black(#000000)",
            DefaultValueFactory = _ => Color.Black,
            CustomParser = result =>
            {
                var value = result.Tokens.SingleOrDefault()?.Value;
                if (value == null)
                    return Color.Black;
                try
                {
                    return ColorTranslator.FromHtml(value);
                }
                catch
                {
                    throw new ArgumentException($"Неверный формат цвета: {value}");
                }
            }
        };
        var spiralStepOption = new Option<double>("--spiralstep")
        {
            Description = "Шаг спирали для размещения слов. По умолчанию: 0.5",
            DefaultValueFactory = _ => 0.5
        };
        var radiusOffsetOption = new Option<double>("--radiusoffset")
        {
            Description = "Смещение радиуса для размещения слов. По умолчанию: 3.0",
            DefaultValueFactory = _ => 3.0
        };
        var indentOption = new Option<int>("--indent")
        {
            Description = "Отступ между словами в пикселях. По умолчанию: 5",
            DefaultValueFactory = _ => 5
        };
        var bgColorOption = new Option<Color>("--bgcolor")
        {
            Description = "Цвет фона (имя или #RRGGBB). По умолчанию: White(#FFFFFF)",
            DefaultValueFactory = _ => Color.White,
            CustomParser = result =>
            {
                var value = result.Tokens.SingleOrDefault()?.Value;
                if (value == null)
                    return Color.White;
                try
                {
                    return ColorTranslator.FromHtml(value);
                }
                catch
                {
                    throw new ArgumentException($"Неверный формат цвета: {value}");
                }
            }
        };
        var outputFormatOption = new Option<ImageFormat>("--outputformat")
        {
            Description = "Формат выходного изображения. По умолчанию: png",
            DefaultValueFactory = _ => ImageFormat.Png,
            CustomParser = result =>
            {
                var value = result.Tokens.SingleOrDefault()?.Value;
                if (value == null)
                    return ImageFormat.Png;
                if (ImageFormatParser.TryParse(value, out var format))
                    return format;
                throw new ArgumentException($"Неверный формат изображения: {value}. Допустимые значения: {ImageFormatParser.GetSupportedFormats()}");
            }
        };
        var outputFileNameOption = new Option<string>("--outputfilename")
        {
            Description = "Имя выходного файла без расширения. По умолчанию: output",
            DefaultValueFactory = _ => "output"
        };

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
                throw new ArgumentException("Максимальный размер шрифта не может быть меньше минимального.");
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
}