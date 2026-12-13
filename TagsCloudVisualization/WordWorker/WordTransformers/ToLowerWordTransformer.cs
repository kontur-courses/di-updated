
namespace TagsCloudVisualization.WordWorker
{
    internal class ToLowerWordTransformer : IWordTransformer
    {
        public string Transform(string word)
        {
            return word.ToLower();
        }
    }
}
