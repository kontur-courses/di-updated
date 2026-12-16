using Autofac;
using System.Drawing;
using TagsCloudVisualization.RectangleTaker;
using TagsCloudVisualization.RectangleTaker.Abstractions;
using TagsCloudVisualization.Visualisation;
using TagsCloudVisualization.Visualisation.Abstraction;
using TagsCloudVisualization.Visualisation.ImageSaver;
using TagsCloudVisualization.Visualisation.Strategy;
using TagsCloudVisualization.WordWorker;
using TagsCloudVisualization.WordWorker.Abstraction;
using TagsCloudVisualization.WordWorker.Tokenizers;
using TagsCloudVisualization.WordWorker.WordTransformers;
using WeCantSpell.Hunspell;

namespace TagsCloudVisualization
{

    //DI 

    public sealed class TagsCloudModule : Module
    {
        private readonly AppSettings settings;

        public TagsCloudModule(AppSettings settings) => this.settings = settings;

        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterInstance(settings);

            RegisterTextProcessing(builder);
            RegisterLayout(builder);
            RegisterRendering(builder);

            builder.RegisterType<TagsCloudGenerator>().AsSelf();
        }

        private void RegisterTextProcessing(ContainerBuilder builder)
        {
            builder.RegisterType<TxtFileReader>().As<IFileReader>();
            builder.RegisterType<OneLineOneWordTokenizer>().As<IWordTokenizer>();
            builder.RegisterType<WordFrequencyCounter>().As<IWordFrequencyCounter>();

            builder.RegisterType<ToLowerWordTransformer>().Keyed<IWordTransformer>("lower");
            builder.RegisterType<BaseFormWordTransformer>().Keyed<IWordTransformer>("base-form");

            builder.Register(_ => LoadDictionary()).SingleInstance();

            builder.Register(context => new CompositeWordTransformer(
                    SplitList(settings.Transformers)
                        .Select(name => context.ResolveKeyed<IWordTransformer>(name))
                        .ToList()))
                .As<IWordTransformer>();

            builder.Register(context =>
            {
                var filter = new WordFilter();
                filter.TakeStopWordsFromFile(
                    Path.Combine(AppContext.BaseDirectory, settings.StopWordsPath),
                    context.Resolve<IFileReader>());
                return filter;
            })
                .As<IWordFilter>()
                .SingleInstance();
        }


        private void RegisterLayout(ContainerBuilder builder)
        {
            var center = new Point(settings.ImageSize.Width / 2, settings.ImageSize.Height / 2);

            builder.Register(_ => new ArchimedeanSpiral(center)).As<ISpiral>();
            builder.RegisterType<PlacementStrategy>().As<IPlacementStrategy>();
            builder.RegisterType<CentripetalCompactor>().As<ICentripetalCompactor>();
            builder.Register(context => new CircularCloudLayouter(
                    center,
                    context.Resolve<ISpiral>(),
                    context.Resolve<IPlacementStrategy>(),
                    context.Resolve<ICentripetalCompactor>()))
                .As<IRectanglePlacer>();

            builder.RegisterType<GdiTextMeasurer>().As<ITextMeasurer>();
            builder.RegisterType<LinearFontSizeCalculator>().As<IFontSizeCalculator>();
            builder.RegisterType<WordCloudLayouter>().As<ICloudLayouter>();
        }

        private void RegisterRendering(ContainerBuilder builder)
        {
            builder.RegisterType<WordCloudRenderer>().As<IImageRenderer>();

            builder.RegisterType<PngImageSaver>().Keyed<IImageSaver>(".png");
            builder.RegisterType<JpegImageSaver>().Keyed<IImageSaver>(".jpg").Keyed<IImageSaver>(".jpeg");
            builder.Register(context => context.ResolveKeyed<IImageSaver>(
                    Path.GetExtension(settings.OutputPath).ToLowerInvariant()))
                .As<IImageSaver>();

            var palette = ParsePalette();
            builder.Register(_ => new MonochromColoringStrategy(palette[0])).Keyed<IColoringStrategy>("mono");
            builder.Register(_ => new RandomColoringStrategy(palette, new Random())).Keyed<IColoringStrategy>("random");
            builder.Register(context => context.ResolveKeyed<IColoringStrategy>(settings.Coloring))
                .As<IColoringStrategy>();
        }

        private IReadOnlyList<Color> ParsePalette() =>
            settings.TextColors
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(ColorTranslator.FromHtml)
                .ToList();

        private WordList LoadDictionary()
        {
            var dictionaryPath = Path.Combine(AppContext.BaseDirectory, settings.DictionaryPath);
            return WordList.CreateFromFiles(dictionaryPath, Path.ChangeExtension(dictionaryPath, ".aff"));
        }

        private static IEnumerable<string> SplitList(string list) =>
          list.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
