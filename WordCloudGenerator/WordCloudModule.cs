using Autofac;
using SixLabors.ImageSharp;
using WordCloudGenerator.Building;
using WordCloudGenerator.Building.Interfaces;
using WordCloudGenerator.Layout;
using WordCloudGenerator.Layout.Interfaces;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Rendering.Interfaces;
using WordCloudGenerator.Words;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator
{
    public class WordCloudModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<TxtWordSource>().As<IWordSource>().SingleInstance();
            builder.RegisterType<WordSourceResolver>().As<IWordSourceResolver>().SingleInstance();
            builder.RegisterType<LowercaseProcessor>().As<IWordProcessor>().SingleInstance();
            builder.RegisterType<WordFrequencyCounter>().As<IWordFrequencyCounter>().SingleInstance();

            builder.Register(_ => new BoringWordsFilter(DefaultBoringWords.Load()))
                .As<IWordFilter>()
                .SingleInstance();

            builder.RegisterType<LinearWordSizeCalculator>().As<IWordSizeCalculator>().SingleInstance();
            builder.Register(_ => new SpiralLayouterFactory())
                .As<ILayouterFactory>()
                .SingleInstance();

            builder.Register(_ => new RandomPaletteScheme(DefaultPalette()))
                .As<IColorScheme>()
                .SingleInstance();

            builder.RegisterType<ImageEncoderResolver>()
                .As<IImageEncoderResolver>()
                .SingleInstance();

            builder.RegisterType<WordCloudRenderer>().As<IWordCloudRenderer>().SingleInstance();
            builder.RegisterType<WordCloudBuilder>().As<IWordCloudBuilder>().SingleInstance();
        }

        private static Color[] DefaultPalette() => new[]
        {
            Color.Blue,
            Color.Red,
            Color.Green,
            Color.Orange,
            Color.PapayaWhip,
        };
    }
}