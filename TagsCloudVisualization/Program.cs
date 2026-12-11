using Autofac;
using SkiaSharp;
using TagsCloudVisualization;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Layout.Abstraction;
using TagsCloudVisualization.Render;
using TagsCloudVisualization.Render.Abstraction;
using TagsCloudVisualization.Words;
using TagsCloudVisualization.Words.Abstraction;

namespace TagsCloudContainer;

public static class Program
{
    public static void Main(string[] args)
    {
        var builder = new ContainerBuilder();

        builder.RegisterType<LowercaseProcessor>()
            .As<IWordProcessor>()
            .SingleInstance();

        builder.RegisterType<WordsFilter>()
            .As<IWordFilter>()
            .SingleInstance();

        builder.RegisterType<FrequencyCounter>()
            .AsSelf();

        builder.RegisterType<CircularLayout>()
            .Keyed<ILayout>("circular");


        builder.RegisterType<WordSizeCalculator>()
            .As<ISizeCalculator>();

        builder.Register(_ => new Random(42))
            .As<Random>()
            .SingleInstance();

        builder.RegisterType<SkiaRender>()
            .As<IRender>();

        builder.RegisterType<SavePngFormat>()
            .Keyed<IImageFormat>("png");

        builder.RegisterType<TagsCloudGenerator>()
            .AsSelf();

        //builder.RegisterType<ConsoleClient>()
        //    .AsSelf();

        //using var container = builder.Build();
        //container.Resolve<ConsoleClient>().Run(args);
    }
}