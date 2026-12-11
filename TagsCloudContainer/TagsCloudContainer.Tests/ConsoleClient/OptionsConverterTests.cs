using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.ConsoleClient;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.Tests.ConsoleClient;

[TestFixture]
public class OptionsConverterTests
{
    private readonly OptionsConverter converter = new(new TextReaderSelector([new TxtTextReader()]));

    [Test]
    public void Convert_ShouldUseGivenSettings_Test()
    {
        var options = new Options
        {
            InputPath = "words.txt",
            OutputPath = "cloud.png",
            MaxWordsCount = 50,
            FontFamilyName = "Times New Roman",
            MinFontSize = 8,
            MaxFontSize = 40,
            FontScaleName = "logarithm",
            ImageWidth = 640,
            ImageHeight = 480,
            BackgroundColorName = "Black",
            ColorNames = ["Red", "Yellow"],
            ColorSchemeName = "cyclic",
            LayoutAlgorithmName = "circular",
            DistanceBetweenTurns = 5,
            AngleStepRadians = 0.3
        };

        var settings = converter
            .Convert(options)
            .Settings;

        settings.Preprocessing.MaxWordsCount
            .Should()
            .Be(50);
        settings.Font
            .Should()
            .BeEquivalentTo(new { FamilyName = "Times New Roman", MinSize = 8f, MaxSize = 40f, ScaleName = "logarithm" });
        settings.Layout
            .Should()
            .BeEquivalentTo(new { AlgorithmName = "circular", DistanceBetweenTurns = 5d, AngleStepRadians = 0.3 });
        settings.Render
            .Should()
            .BeEquivalentTo(new
            {
                ImageSize = new Size(640, 480),
                BackgroundColor = Color.Black,
                Palette = new[] { Color.Red, Color.Yellow },
                ColorSchemeName = "cyclic"
            });
    }

    [Test]
    public void Convert_ShouldReadExcludedWordsFromFile_Test()
    {
        var excludedWordsPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.txt");
        File.WriteAllLines(excludedWordsPath, [" облако ", "", "Тег"]);
        var options = new Options
        {
            InputPath = "words.txt",
            OutputPath = "cloud.png",
            ExcludedWordsPath = excludedWordsPath
        };

        try
        {
            converter
                .Convert(options)
                .Settings.Preprocessing.ExcludedWords
                .Should()
                .BeEquivalentTo(["облако", "Тег"]);
        }
        finally
        {
            File.Delete(excludedWordsPath);
        }
    }
}
