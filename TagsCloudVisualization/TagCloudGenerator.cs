using TagsCloudVisualization.Visualisation.Abstraction;
using TagsCloudVisualization.WordWorker.Abstraction;

namespace TagsCloudVisualization
{


    public sealed class TagsCloudGenerator
    {
        private readonly AppSettings settings;
        private readonly IFileReader reader;
        private readonly IWordTokenizer tokenizer;
        private readonly IWordTransformer transformer;
        private readonly IReadOnlyList<IWordFilter> filters;
        private readonly IWordFrequencyCounter counter;
        private readonly ICloudLayouter layouter;
        private readonly IImageRenderer renderer;
        private readonly IColoringStrategy coloring;
        private readonly IImageSaverProvider saverProvider;

        public TagsCloudGenerator(
            AppSettings settings,
            IFileReader reader,
            IWordTokenizer tokenizer,
            IWordTransformer transformer,
            IEnumerable<IWordFilter> filters,
            IWordFrequencyCounter counter,
            ICloudLayouter layouter,
            IImageRenderer renderer,
            IColoringStrategy coloring,
            IImageSaverProvider saverProvider)
        {
            this.settings = settings;
            this.reader = reader;
            this.tokenizer = tokenizer;
            this.transformer = transformer;
            this.filters = filters.ToList();
            this.counter = counter;
            this.layouter = layouter;
            this.renderer = renderer;
            this.coloring = coloring;
            this.saverProvider = saverProvider;
        }

        public void Generate() => Generate(settings.InputPath, settings.OutputPath);

        public void Generate(string inputPath, string outputPath)
        {
            var saver = saverProvider.GetSaver(outputPath);

            var words = tokenizer.Tokenize(reader.Read(inputPath))
                .Select(transformer.Transform)
                .Where(IsAllowed);

            var placedWords = layouter.Layout(counter.CountAndSorting(words));

            using var image = renderer.Render(placedWords, coloring);
            saver.Save(image, outputPath);
        }

        private bool IsAllowed(string word) => filters.All(filter => filter.IsAllowed(word));
    }
}
