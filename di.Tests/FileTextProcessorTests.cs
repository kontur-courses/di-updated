using AwesomeAssertions;
using FractalPainting.Abstractions;
using FractalPainting.Infrastructure;

namespace di.Tests;

public class FileTextProcessorTests
{
    [Test]
    public void Process_AppliesTransformersInOrderBeforeFiltering()
    {
        var processor = new FileTextProcessor(
            [new Transformer(word => word + "Ы"), new Transformer(word => word.ToLowerInvariant())],
            [new Filter(word => word != "коты")]);

        var result = processor.Process(["КОТ", "СлоН"]);

        result.Should().Equal("слоны");
    }

    [Test]
    public void Process_KeepsOnlyWordsAcceptedByEveryFilter()
    {
        var processor = new FileTextProcessor([],
            [new Filter(word => word.Length > 2), new Filter(word => !word.StartsWith('к'))]);

        var result = processor.Process(["дом", "я", "кот", "лес", "дом"]);

        result.Should().Equal("дом", "лес", "дом");
    }

    [Test]
    public void Process_WithoutFiltersOrTransformersPreservesInput()
    {
        var processor = new FileTextProcessor([], []);

        processor.Process(["Дом", "и", "Дом"]).Should().Equal("Дом", "и", "Дом");
    }

    private sealed class Transformer(Func<string, string> transform) : IWordTransformer
    {
        public string Transform(string word) => transform(word);
    }

    private sealed class Filter(Func<string, bool> isAllowed) : IWordFilter
    {
        public bool IsAllowed(string word) => isAllowed(word);
    }
}
