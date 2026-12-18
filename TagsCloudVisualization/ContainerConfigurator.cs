using Autofac;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Layout.Interfaces;
using TagsCloudVisualization.Render;
using TagsCloudVisualization.Render.Interfaces;
using TagsCloudVisualization.Words;
using TagsCloudVisualization.Words.Interfaces;

namespace TagsCloudVisualization;

public static class ContainerConfigurator
{
    public static IContainer Build()
    {
        var builder = new ContainerBuilder();


        builder.RegisterType<TxtFileWordParser>().As<IWordParser>().SingleInstance();

        builder.RegisterType<WordsFilter>().As<IWordFilter>().SingleInstance();

        builder.RegisterType<FrequencyCounter>().AsSelf().SingleInstance();

        builder.RegisterType<CircularLayout>().As<ILayout>().SingleInstance();

        builder.RegisterType<WordSizeCalculator>().As<ISizeCalculator>().SingleInstance();

        builder.RegisterType<SkiaRender>().As<IRenderer>().SingleInstance();

        builder.RegisterType<SavePngFormat>().As<IImageFormat>().SingleInstance();

        builder.RegisterType<RandomColorScheme>().As<IColorScheme>().SingleInstance();

        builder.Register(_ => new Random(42)).As<Random>().SingleInstance();

        builder.RegisterType<TagsCloudGenerator>().AsSelf();


        return builder.Build();
    }
}