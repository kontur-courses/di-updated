using System.Drawing;
using TagCloud.Abstractions;
using TagCloud.Implementations;

namespace TagCloud.DI;

using Autofac;

public class TagCloudModule(string wordsFile, string stopWordsFile) : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        var center = new Point(0, 0);
        builder.Register(ctx => new ArchimedeanSpiral(center)).As<ISpiral>();
        builder.RegisterType<CenterShifter>().As<ICenterShifter>();
        builder.Register(ctx =>
            {
                var spiral = ctx.Resolve<ISpiral>();
                var shifter = ctx.Resolve<ICenterShifter>();
                return new CircularCloudLayouter(center, spiral, shifter);
            })
            .As<CircularCloudLayouterBase>();

        builder.RegisterType<PngSaver>().As<IImageSaver>().SingleInstance();
        builder.RegisterInstance(new FileWordsSource(wordsFile)).As<IWordsSource>();

        builder.RegisterInstance(new FileStopWordsProvider(stopWordsFile)).As<IStopWordsProvider>();
        builder.RegisterType<StopWordsFilter>().As<IWordFilter>().SingleInstance();

        builder.RegisterType<LowercasePreprocessor>().As<IWordPreprocessor>().SingleInstance();
        builder.RegisterType<FrequencyCalculator>().As<IFrequencyCalculator>().SingleInstance();
        builder.RegisterType<LinearFontSizeMapper>().As<IFontSizeMapper>().SingleInstance();
        builder.RegisterType<TagCloudRenderer>().As<ITagCloudRenderer>();

        builder.RegisterType<CircularTagPlacer>().As<ITagPlacer>();

        builder.RegisterType<TagCloudGenerator>();
    }
}
