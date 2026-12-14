namespace TagsCloudVisualization.WordWorker.WordTransformers
{
    internal class ToLowerWordTransformer : IWordTransformer
    {
        public string Transform(string word)
        {
            return word.ToLower();
        }
    }
}
