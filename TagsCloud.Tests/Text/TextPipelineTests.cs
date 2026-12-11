using Autofac;
using FluentAssertions;
using TagsCloud.Text;
using TagsCloud.Text.MorphAnalysis;
using TagsCloud.Text.WordProcessing;

namespace TagsCloud.Tests.Text;

public class TextPipelineTests
{
    [Test]
    public void NounFilter_CountsDifferentFormsAsOneLowercaseLemma()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule(new TextModule(new HashSet<PartOfSpeech> { PartOfSpeech.Noun }));
        using var container = builder.Build();
        var processor = container.Resolve<WordProcessor>();
        var counter = container.Resolve<WordFrequencyCounter>();

        var words = processor.Process(["Кот", "и", "кота", "над", "котом", "тетрадью"]);

        counter.Count(words).Should().Equal(new WordFrequency("кот", 3), new WordFrequency("тетрадь", 1));
    }
}
