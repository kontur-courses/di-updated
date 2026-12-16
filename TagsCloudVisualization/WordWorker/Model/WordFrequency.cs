using TagsCloudVisualization.WordWorker.Abstraction;

namespace TagsCloudVisualization.WordWorker.Model
{
    public record WordFrequency
    {
        public string Word { get; init; }
        public int Frequency { get; init; }

        public WordFrequency(string word, int frequency)
        {
            Word = word;
            Frequency = frequency;
        }
    }
}
    