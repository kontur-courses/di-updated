using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Configuration;
using TagsCloudVisualization.Text;

namespace TagsCloudVisualization.Tests;

/// <summary>
/// Проверка каждого этапа обработки слов по отдельности
/// </summary>
[TestFixture]
public class WordProcessorTests
{
    /// <summary>
    /// Фильтр пропускает скучные слова независимо от регистра, а у остальных сохраняет регистр
    /// </summary>
    [Test]
    public void Process_WordFilter_PreservesCaseOfRemainingWords()
    {
        var config = new CloudConfig { InputFile = "words.txt", Images = [], BoringWords = ["и"] };
        var filter = new WordFilter();

        var words = filter.Process([" Ёж ", "И", " ", "ЛЕС"], config);

        words.Should().Equal("Ёж", "ЛЕС");
    }

    /// <summary>
    /// При смене регистра в списке остаются и скучные слова, и повторы
    /// </summary>
    [Test]
    public void Process_LowerCaseProcessor_KeepsAllWords()
    {
        var config = new CloudConfig { InputFile = "words.txt", Images = [], BoringWords = ["и"] };
        var processor = new LowerCaseProcessor();

        var words = processor.Process(["Ёж", "И", "ЁЖ"], config);

        words.Should().Equal("ёж", "и", "ёж");
    }
}