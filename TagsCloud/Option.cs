using CommandLine;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloud
{
    internal sealed class Options
    {
        [Option('i', "input", Required = true, HelpText = "Файл со словами, по одному в строке.")]
        public string Input { get; set; } = "";

        [Option('o', "output", Default = "cloud.png",
            HelpText = "Выходной файл. Формат определяется расширением: .png, .jpg, .jpeg.")]
        public string Output { get; set; } = "";

        [Option("width", Default = 1000, HelpText = "Ширина изображения в пикселях.")]
        public int Width { get; set; }

        [Option("height", Default = 800, HelpText = "Высота изображения в пикселях.")]
        public int Height { get; set; }

        [Option("font", Default = "Arial", HelpText = "Семейство шрифта.")]
        public string FontFamily { get; set; } = "";

        [Option("min-font", Default = 12f, HelpText = "Минимальный размер шрифта.")]
        public float MinFontSize { get; set; }

        [Option("max-font", Default = 72f, HelpText = "Максимальный размер шрифта.")]
        public float MaxFontSize { get; set; }

        [Option("background", Default = "White", HelpText = "Цвет фона: имя (White) или #RRGGBB.")]
        public string Background { get; set; } = "";

        [Option("coloring", Default = "mono", HelpText = "Алгоритм раскраски слов: mono | random.")]
        public string Coloring { get; set; } = "";

        [Option("colors", Default = "Black",
            HelpText = "Цвета слов через запятую. Для mono берётся первый, для random - вся палитра.")]
        public string Colors { get; set; } = "";

        [Option("stop-words", Default = AppSettings.DefaultStopWordsPath,
            HelpText = "Файл со скучными словами (по одному в строке).")]
        public string StopWords { get; set; } = "";

        [Option("transformers", Default = "lower,base-form",
            HelpText = "Цепочка обработки слов через запятую, применяется слева направо: lower, base-form.")]
        public string Transformers { get; set; } = "";

        [Option("dictionary", Default = AppSettings.DefaultDictionaryPath,
            HelpText = "Словарь Hunspell (.dic) для base-form; рядом должен лежать одноимённый .aff.")]
        public string Dictionary { get; set; } = "";

        public AppSettings ToSettings() => new(
            InputPath: Input,
            OutputPath: Output,
            ImageSize: new Size(Width, Height),
            FontFamily: FontFamily,
            MinFontSize: MinFontSize,
            MaxFontSize: MaxFontSize,
            BackgroundColor: ColorTranslator.FromHtml(Background),
            StopWordsPath: StopWords,
            Coloring: Coloring,
            TextColors: Colors,
            Transformers: Transformers,
            DictionaryPath: Dictionary);
    }
}
