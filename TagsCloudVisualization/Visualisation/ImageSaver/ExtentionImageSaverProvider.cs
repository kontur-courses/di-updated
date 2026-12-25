using TagsCloudVisualization.Visualisation.Abstraction;

namespace TagsCloudVisualization.Visualisation.ImageSaver
{

    public sealed class ExtensionImageSaverProvider : IImageSaverProvider
    {
        private readonly IReadOnlyList<IImageSaver> savers;

        public ExtensionImageSaverProvider(IEnumerable<IImageSaver> savers) =>
            this.savers = savers.ToList();

        public IImageSaver GetSaver(string filePath)
        {
            var extension = Path.GetExtension(filePath);

            return savers.FirstOrDefault(saver =>
                       saver.SupportedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                   ?? throw new NotSupportedException(
                       $"Формат изображения '{extension}' не поддерживается. " +
                       $"Поддерживаются: {string.Join(", ", savers.SelectMany(s => s.SupportedExtensions))}.");
        }
    }
}
