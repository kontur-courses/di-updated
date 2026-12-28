using System.Text.Json;
using FluentAssertions;
using NUnit.Framework;
using SkiaSharp;
using TagsCloudVisualization.Configuration;

namespace TagsCloudVisualization.Tests;

/// <summary>
/// Проверка всей программы от чтения настроек до сохранения облака
/// </summary>
[TestFixture]
public class ProgramTests
{
    /// <summary>
    /// Папка с исходным текстом и картинками для одной проверки
    /// </summary>
    private DirectoryInfo directory = null!;

    /// <summary>
    /// Для каждого запуска используем отдельную папку, чтобы не подобрать результат прошлого теста
    /// </summary>
    [SetUp]
    public void CreateDirectory()
    {
        directory = Directory.CreateTempSubdirectory();
    }

    /// <summary>
    /// Удаляет файлы, созданные за время проверки
    /// </summary>
    [TearDown]
    public void DeleteDirectory()
    {
        directory.Delete(true);
    }

    /// <summary>
    /// Проверяет, что по одному тексту получились две картинки нужных форматов и размеров
    /// </summary>
    [Test]
    public void Main_TwoImages_SavesPngAndJpeg()
    {
        var png = new ImageConfig
        {
            FileName = "out/cloud.png", Width = 320, Height = 200, Colors = ["#FF0000", "#0000FF", "#00FF00"]
        };
        var jpeg = new ImageConfig { FileName = "cloud.JPG", Width = 250, Height = 300 };

        var result = Run(["Лес", "лес", "и", "гора"], png, jpeg);

        result.Should().Be(0);
        using var first = ReadImage(png, SKEncodedImageFormat.Png);
        using var second = ReadImage(jpeg, SKEncodedImageFormat.Jpeg);
        var colors = first.Pixels.ToHashSet();
        colors.Should().Contain(SKColors.Red).And.Contain(SKColors.Blue).And.NotContain(SKColors.Lime);
        second.Pixels.Should().Contain(color => color.Red < 100);
    }

    /// <summary>
    /// Если все слова скучные, на картинке должен остаться только заданный фон
    /// </summary>
    [Test]
    public void Main_OnlyBoringWords_SavesEmptyBackground()
    {
        var image = new ImageConfig { FileName = "empty.png", Background = "#235681", Width = 50, Height = 40 };

        var result = Run(["И", " и ", ""], image);

        result.Should().Be(0);
        using var bitmap = ReadImage(image, SKEncodedImageFormat.Png);
        bitmap.Pixels.Distinct().Should().Equal(SKColor.Parse(image.Background));
    }

    /// <summary>
    /// Записывает текст и настройки рядом, чтобы проверить работу с относительными путями
    /// </summary>
    private int Run(string[] words, params ImageConfig[] images)
    {
        var config = new CloudConfig { InputFile = "words.txt", Images = images, BoringWords = ["и"] };
        File.WriteAllLines(Path.Combine(directory.FullName, config.InputFile), words);
        var path = Path.Combine(directory.FullName, "config.json");
        File.WriteAllText(path, JsonSerializer.Serialize(config));
        return Program.Main([path]);
    }

    /// <summary>
    /// Определяет формат по содержимому файла и сверяет размеры с конфигом
    /// </summary>
    private SKBitmap ReadImage(ImageConfig image, SKEncodedImageFormat format)
    {
        using var codec = SKCodec.Create(Path.Combine(directory.FullName, image.FileName));
        codec.EncodedFormat.Should().Be(format);
        codec.Info.Width.Should().Be(image.Width);
        codec.Info.Height.Should().Be(image.Height);
        return SKBitmap.Decode(codec);
    }
}