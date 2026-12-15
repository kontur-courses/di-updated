namespace TagsCloudVisualization.WordWorker.WordTransformers
{
    public class ToLowerWordTransformer : IWordTransformer
    {
        public string Transform(string word)
        {
            return word.ToLower();
        }
    }
}
