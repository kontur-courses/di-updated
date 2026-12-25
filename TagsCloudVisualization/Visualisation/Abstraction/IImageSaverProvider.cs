namespace TagsCloudVisualization.Visualisation.Abstraction
{
    public interface IImageSaverProvider
    {
        IImageSaver GetSaver(string filePath);
    }
}
