using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Text;

namespace TagsCloudVisualization.Tests;

/// <summary>
/// Проверка подготовки слов к раскладке
/// </summary>
[TestFixture]
public class WordCounterTests
{
    /// <summary>
    /// Проверяет, что пробелы и регистр не влияют на частоту и отбор слов
    /// </summary>
    [Test]
    public void Count_MixedCaseAndEmptyLines_GroupsWordsAndSkipsBoringWords()
    {
        var config = new CloudConfig { InputFile = "words.txt", Images = [], BoringWords = ["И", " В "] };
        var counter = new WordCounter([new WordFilter(), new LowerCaseProcessor()]);

        var words = counter.Count(["лес", " и ", "Ёж", "В", "", "  ", "ёж ", " ЁЖ", "ЛЕС"], config);

        words.Should().Equal(("ёж", 3), ("лес", 2));
    }

    /// <summary>
    /// При равной частоте сохраняем порядок первого появления слов в файле
    /// </summary>
    [Test]
    public void Count_EqualFrequencies_PreservesOrder()
    {
        var config = new CloudConfig { InputFile = "words.txt", Images = [], BoringWords = [] };
        var counter = new WordCounter([new WordFilter(), new LowerCaseProcessor()]);

        var words = counter.Count(["я", "и", "ты"], config);

        words.Should().Equal(("я", 1), ("и", 1), ("ты", 1));
    }
}