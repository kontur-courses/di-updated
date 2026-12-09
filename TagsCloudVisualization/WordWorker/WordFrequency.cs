
namespace TagsCloudVisualization.FileFormater.WordWorker
{
    public record WordFrequency
    {
        string Word { get; init; }
        int Frequency { get; set; }
    }
}
