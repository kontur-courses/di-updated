using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using SkiaSharp;
using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Drawing;
using TagsCloudVisualization.Layout;

namespace TagsCloudVisualization.Tests;

/// <summary>
/// Проверка отрисовки слов
/// </summary>
[TestFixture]
public class CloudImageTests
{
    /// <summary>
    /// Размер шрифта должен расти и для редких, и для частых слов
    /// </summary>
    [TestCase(1)]
    [TestCase(1000)]
    public void GetFontSize_MoreOccurrences_IncreasesSize(int count)
    {
        CloudImage.GetFontSize(count + 1).Should().BeGreaterThan(CloudImage.GetFontSize(count));
    }

    /// <summary>
    /// Проверяет переход к началу палитры после последнего цвета
    /// </summary>
    [Test]
    public void GetColor_ThirdWordAndTwoColors_UsesFirstColor()
    {
        var image = new ImageConfig { FileName = "cloud.png", Colors = ["#FF0000", "#0000FF"] };

        new Palette().GetColor(2, image).Should().Be(SKColors.Red);
    }

    /// <summary>
    /// Проверяет, что длинное слово целиком помещается в узкую картинку
    /// </summary>
    [Test]
    public void Draw_LongWord_LeavesSpaceOnBothSides()
    {
        var image = new ImageConfig { FileName = "cloud.png", Width = 180, Height = 300, Gap = 24 };
        var cloud = new CloudImage(new Palette());

        using var bitmap = cloud.Draw([("электричка", 1)], image, new CircularCloudLayouter(Point.Empty));

        bitmap.Pixels.Should().Contain(color => color != SKColors.White);
        for (var y = 0; y < image.Height; y++)
        {
            bitmap.GetPixel(0, y).Should().Be(SKColors.White);
            bitmap.GetPixel(image.Width - 1, y).Should().Be(SKColors.White);
        }
    }

    /// <summary>
    /// С некорректными размерами не пытаемся выделить память под картинку
    /// </summary>
    [TestCase(0, 100)]
    [TestCase(100, -1)]
    public void Draw_InvalidDimensions_ThrowsInvalidDataException(int width, int height)
    {
        var image = new ImageConfig { FileName = "cloud.png", Width = width, Height = height };
        var cloud = new CloudImage(new Palette());

        var draw = () => cloud.Draw([], image, new CircularCloudLayouter(Point.Empty));

        draw.Should().Throw<InvalidDataException>();
    }
}