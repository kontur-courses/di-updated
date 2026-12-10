using Autofac;
using TagsCloud.Text.MorphAnalysis;
using TagsCloud.Text.WordProcessing;
using TagsCloud.Text.WordReading;

namespace TagsCloud.Text;

public class TextModule(IReadOnlySet<WordClass> allowedWordClasses) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<TxtWordReader>().Keyed<IWordReader>(".txt");
        builder.RegisterType<FileWordReader>().As<IWordReader>();

        builder.RegisterType<PullentiAnalyzer>().As<IMorphAnalyzer>().SingleInstance();

        builder.Register(c => new PartOfSpeechFilter(
                c.Resolve<IMorphAnalyzer>(), allowedWordClasses))
            .As<IWordProcessingStep>();
        builder.RegisterType<LemmaStep>().As<IWordProcessingStep>();
        builder.RegisterType<LowerCaseStep>().As<IWordProcessingStep>();

        builder.RegisterType<WordProcessor>();
        builder.RegisterType<WordFrequencyCounter>();
    }
}
