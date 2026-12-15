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

            builder.Register(_ => new BoringWordsFilter(DefaultBoringWords()))
                .As<IWordFilter>()
                .SingleInstance();

            builder.RegisterType<LinearWordSizeCalculator>().As<IWordSizeCalculator>().SingleInstance();
            builder.Register(_ => new SpiralLayouterFactory(1f, 0.1f, 0.1f))
                .As<ILayouterFactory>()
                .SingleInstance();

            builder.Register(_ => new RandomPaletteScheme(DefaultPalette()))
                .As<IColorScheme>()
                .SingleInstance();

            builder.RegisterType<WordCloudRenderer>().As<IWordCloudRenderer>().SingleInstance();
            builder.RegisterType<WordCloudBuilder>().As<IWordCloudBuilder>().SingleInstance();
        }

        private static IEnumerable<string> DefaultBoringWords() => new[]
        {
            "a", "an", "the",

            "about", "above", "across", "after", "against", "along", "among", "around",
            "at", "before", "behind", "below", "beneath", "beside", "between", "beyond",
            "by", "despite", "down", "during", "except", "for", "from", "in", "inside",
            "into", "like", "near", "of", "off", "on", "onto", "out", "outside", "over",
            "past", "since", "through", "throughout", "till", "to", "toward", "towards",
            "under", "underneath", "until", "up", "upon", "with", "within", "without",

            "i", "me", "my", "mine", "myself",
            "you", "your", "yours", "yourself", "yourselves",
            "he", "him", "his", "himself",
            "she", "her", "hers", "herself",
            "it", "its", "itself",
            "we", "us", "our", "ours", "ourselves",
            "they", "them", "their", "theirs", "themselves",

            "this", "that", "these", "those",
            "who", "whom", "whose", "which", "what",
            "whatever", "whoever", "whichever", "whomever",

            "all", "another", "any", "anybody", "anyone", "anything",
            "both", "each", "either", "everybody", "everyone", "everything",
            "few", "many", "most", "much", "neither", "nobody", "none",
            "nothing", "one", "other", "others", "several", "some",
            "somebody", "someone", "something", "such",

            "and", "but", "or", "nor", "so", "yet",
            "because", "although", "though", "while", "whereas",
            "if", "unless", "whether", "since", "as", "than",
        };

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