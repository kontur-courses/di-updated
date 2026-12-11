using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Saving;
using TagsCloudContainer.Core.Tags;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.Core.Generation;

public sealed class TagCloudGenerator : ITagCloudGenerator
{
    private readonly TextReaderSelector textReaderSelector;
    private readonly WordPreprocessor wordPreprocessor;
    private readonly IWordFrequencyCounter frequencyCounter;
    private readonly TagsBuilder tagsBuilder;
    private readonly ICloudRenderer renderer;
    private readonly ImageSaverSelector imageSaverSelector;

    public TagCloudGenerator(TextReaderSelector textReaderSelector, WordPreprocessor wordPreprocessor,
        IWordFrequencyCounter frequencyCounter, TagsBuilder tagsBuilder, ICloudRenderer renderer,
        ImageSaverSelector imageSaverSelector)
    {
        this.textReaderSelector = textReaderSelector;
        this.wordPreprocessor = wordPreprocessor;
        this.frequencyCounter = frequencyCounter;
        this.tagsBuilder = tagsBuilder;
        this.renderer = renderer;
        this.imageSaverSelector = imageSaverSelector;
    }

    public void Generate(TagCloudRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var settings = request.Settings;
        var imageSaver = imageSaverSelector.Select(request.OutputPath);
        
        var rawWords = textReaderSelector
            .Select(request.InputPath)
            .ReadWords(request.InputPath);
        
        var words = wordPreprocessor
            .Preprocess(rawWords, settings.Preprocessing)
            .Take(settings.Preprocessing.MaxWordsCount);
        
        var frequencies = frequencyCounter.Count(words);
        if (frequencies.Count == 0)
            throw new InvalidOperationException(
                $"File '{request.InputPath}' hasn't got words left after preprocesing");

        var tags = tagsBuilder.Build(frequencies, settings.Font, settings.Layout);
        using var image = renderer.Render(tags, settings.Font.FamilyName, settings.Render);
        imageSaver.Save(image, request.OutputPath);
    }
}
