using TagsCloudContainer.Core.Domain;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Reading;
using TagsCloudContainer.Core.Tokenization;

namespace TagsCloudContainer.Core.Analysis;

public class TextAnalyzer : ITextAnalyzer
{
    private readonly ITextReaderProvider readerProvider;
    private readonly ITextTokenizer tokenizer;
    private readonly IWordPreprocessor preprocessor;
    private readonly IWordCounter wordCounter;

    public TextAnalyzer(
        ITextReaderProvider readerProvider,
        ITextTokenizer tokenizer,
        IWordPreprocessor preprocessor,
        IWordCounter wordCounter)
    {
        this.readerProvider = readerProvider;
        this.tokenizer = tokenizer;
        this.preprocessor = preprocessor;
        this.wordCounter = wordCounter;
    }

    public IReadOnlyList<WeightedWord> AnalyzeFile(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var reader = readerProvider.GetReader(filePath);
        var content = reader.Read(filePath);
        var rawWords = tokenizer.Tokenize(content);
        var processedWords = preprocessor.Process(rawWords);
        return wordCounter.Count(processedWords);
    }
}
