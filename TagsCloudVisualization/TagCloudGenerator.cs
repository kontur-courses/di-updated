using TagsCloudVisualization.RectangleTaker.Abstractions;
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
        private readonly IWordFilter filter;
        private readonly IWordFrequencyCounter counter;
        private readonly ICloudLayouter layouter;
        private readonly IImageRenderer renderer;
        private readonly IColoringStrategy coloring;
        private readonly IImageSaver saver;

        public TagsCloudGenerator(
            AppSettings settings,
            IFileReader reader,
            IWordTokenizer tokenizer,
            IWordTransformer transformer,
            IWordFilter filter,
            IWordFrequencyCounter counter,
            ICloudLayouter layouter,
            IImageRenderer renderer,
            IColoringStrategy coloring,
            IImageSaver saver)
        {
            this.settings = settings;
            this.reader = reader;
            this.tokenizer = tokenizer;
            this.transformer = transformer;
            this.filter = filter;
            this.counter = counter;
            this.layouter = layouter;
            this.renderer = renderer;
            this.coloring = coloring;
            this.saver = saver;
        }

        public void Generate()
        {
            var words = tokenizer.Tokenize(reader.Read(settings.InputPath))
                .Select(transformer.Transform)
                .Where(filter.IsAllowed);

            var placedWords = layouter.Layout(counter.Count(words));

            using var image = renderer.Render(placedWords, coloring);
            saver.Save(image, settings.OutputPath);
        }
    }
}
