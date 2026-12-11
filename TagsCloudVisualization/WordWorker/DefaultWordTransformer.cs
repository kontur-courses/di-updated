
namespace TagsCloudVisualization.WordWorker
{
    internal class DefaultWordTransformer : IWordTransformer
    {
        public string Transform(string word)
        {
            return word.ToLower();
        }
    }
}
