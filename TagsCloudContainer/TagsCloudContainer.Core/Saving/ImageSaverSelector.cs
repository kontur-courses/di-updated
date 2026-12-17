namespace TagsCloudContainer.Core.Saving;

public sealed class ImageSaverSelector
{
    private readonly IReadOnlyList<IImageSaver> savers;

    public ImageSaverSelector(IEnumerable<IImageSaver> savers)
    {
        ArgumentNullException.ThrowIfNull(savers);

        this.savers = savers.ToList();
    }

    public IImageSaver Select(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        return savers.FirstOrDefault(saver => saver.CanSave(filePath))
            ?? throw new NotSupportedException($"No image saver supports file '{filePath}'");
    }
}
