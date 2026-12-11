using WeCantSpell.Hunspell;

namespace TagsCloudVisualization.WordWorker
{
    internal class WordFilter : IWordFilter
    {
        public HashSet<string> StopWords = new HashSet<string>();

        public void TakeStopWordsFromFile(string path)
        {
            var reader = new TxtFileReader();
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
