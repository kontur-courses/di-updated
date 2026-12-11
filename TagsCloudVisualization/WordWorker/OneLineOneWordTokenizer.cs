

namespace TagsCloudVisualization.WordWorker
{
    public class OneLineOneWordTokenizer : IWordTokenizer
    {
        public IEnumerable<string> Tokenize(string text)
        {
            var words = text.Split(["\n", "\r"], StringSplitOptions.RemoveEmptyEntries);

            foreach(var word in words)
                yield return word;
        }
    }
}
