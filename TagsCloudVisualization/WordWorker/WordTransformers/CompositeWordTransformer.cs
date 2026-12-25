using TagsCloudVisualization.WordWorker.Abstraction;

namespace TagsCloudVisualization.WordWorker.WordTransformers
{
    public sealed class CompositeWordTransformer : IWordTransformer
    {
        private readonly IReadOnlyList<IWordTransformer> transformers;

        public CompositeWordTransformer(IEnumerable<IWordTransformer> transformers) =>
            this.transformers = transformers.ToList();

        public string Transform(string word) =>
            transformers.Aggregate(word, (current, transformer) => transformer.Transform(current));
    }
}
