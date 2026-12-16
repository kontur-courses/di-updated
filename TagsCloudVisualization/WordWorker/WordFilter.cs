using WeCantSpell.Hunspell;
using TagsCloudVisualization.WordWorker.Abstraction;

namespace TagsCloudVisualization.WordWorker
{
    public class WordFilter : IWordFilter
    {
        private HashSet<string> StopWords = new HashSet<string>();

        public void TakeStopWordsFromFile(string path, IFileReader reader)
        {
            reader.Read(path).Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
                .ToList().ForEach(word => StopWords.Add(word.Trim()));
        }

        public bool IsAllowed(string word) => !StopWords.Contains(word);

        public bool AddStopWord(string word)
        {
            return StopWords.Add(word);
        }

        public bool RemoveStopWord(string word)
        {
            return StopWords.Remove(word);
        }
    }
}
