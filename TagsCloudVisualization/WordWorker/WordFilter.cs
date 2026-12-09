namespace TagsCloudVisualization.WordWorker
{
    internal class WordFilter : IWordFilter
    {
        // Тут у меня вопрос.
        // Стоит ли делать методы для работы с этим hashset'ом или нет?
        public HashSet<string> StopWords = new HashSet<string>()
        {"Тут будет куча слов" };

        public bool IsAllowed(string word) => !StopWords.Contains(word);

        // вот типо такого как будто смысла не особо много,
        // но может быть полезно для расширения функционала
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
