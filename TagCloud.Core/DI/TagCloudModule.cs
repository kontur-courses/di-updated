using System.Drawing;
using Autofac;
using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;
using TagCloud.Abstractions.WordsSource;
using TagCloud.Implementations;
using TagCloud.Implementations.Generics;

namespace TagCloud.DI;

public class TagCloudModule(string wordsFile, string stopWordsFile) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        var center = new Point(0, 0);

        // ---------- Spiral & Layouter ----------
        builder.Register(ctx => new ArchimedeanSpiral(center)).As<ISpiral>();
        builder.RegisterType<CenterShifter>().As<ICenterShifter>();
        builder.Register(ctx =>
            {
                var spiral = ctx.Resolve<ISpiral>();
                var shifter = ctx.Resolve<ICenterShifter>();
                return new CircularCloudLayouter(center, spiral, shifter);
            })
            .As<CircularCloudLayouterBase>();

        // ---------- Words Source Providers ----------
        builder.RegisterAssemblyTypes(typeof(TxtWordsSourceProvider).Assembly)
            .AssignableTo<IWordsProvider<IWordsSource>>()
            .As<IWordsProvider<IWordsSource>>()
            .SingleInstance();

        // ---------- Generic Factory for Words ----------
        builder.RegisterType<SourceFactory<IWordsSource>>()
            .As<ISourceFactory<IWordsSource>>()
            .SingleInstance();

        builder.Register(ctx =>
        {
            var factory = ctx.Resolve<ISourceFactory<IWordsSource>>();
            return factory.Create(wordsFile);
        })
        .As<IWordsSource>()
        .SingleInstance();

        // ---------- StopWords Providers ----------
        builder.RegisterAssemblyTypes(typeof(TxtStopWordsTxtProvider).Assembly)
            .AssignableTo<IWordsProvider<IStopWordsProvider>>()
            .As<IWordsProvider<IStopWordsProvider>>()
            .SingleInstance();

        // ---------- Generic Factory for StopWords ----------
        builder.RegisterType<SourceFactory<IStopWordsProvider>>()
            .As<ISourceFactory<IStopWordsProvider>>()
            .SingleInstance();

        builder.Register(ctx =>
        {
            var factory = ctx.Resolve<ISourceFactory<IStopWordsProvider>>();
            return factory.Create(stopWordsFile);
        })
        .As<IStopWordsProvider>()
        .SingleInstance();

        // ---------- StopWords Filter ----------
        builder.RegisterType<StopWordsFilter>().As<IWordFilter>().SingleInstance();

        // ---------- Other Components ----------
        builder.RegisterType<LowercasePreprocessor>().As<IWordPreprocessor>().SingleInstance();
        builder.RegisterType<FrequencyCalculator>().As<IFrequencyCalculator>().SingleInstance();
        builder.RegisterType<LinearFontSizeMapper>().As<IFontSizeMapper>().SingleInstance();
        builder.RegisterType<TagCloudRenderer>().As<ITagCloudRenderer>();
        builder.RegisterType<CircularTagPlacer>().As<ITagPlacer>();

        builder.RegisterType<TagCloudGenerator>();
    }
}
