using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.TextReading;
using Zenject;

namespace TagsCloudContainer.Core.Installers;

public sealed class TextProcessingInstaller : Installer<TextProcessingInstaller>
{
    public override void InstallBindings()
    {
        Container
            .Bind<ITextReader>()
            .To<TxtTextReader>()
            .AsSingle();
        Container
            .Bind<TextReaderSelector>()
            .AsSingle();

        Container
            .Bind<IWordNormalizer>()
            .To<TrimNormalizer>()
            .AsSingle();
        Container
            .Bind<IWordNormalizer>()
            .To<LowerCaseNormalizer>()
            .AsSingle();

        Container
            .Bind<IWordFilter>()
            .To<EmptyWordFilter>()
            .AsSingle();
        Container
            .Bind<IWordFilter>()
            .To<BoringWordsFilter>()
            .AsSingle();
        Container
            .Bind<IWordFilter>()
            .To<ExcludedWordsFilter>()
            .AsSingle();
        Container
            .Bind<WordPreprocessor>()
            .AsSingle();

        Container
            .Bind<IWordFrequencyCounter>()
            .To<WordFrequencyCounter>()
            .AsSingle();
    }
}
