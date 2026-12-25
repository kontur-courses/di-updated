namespace TagsCloudVisualization.WordWorker.Abstraction
{
  
    public class ExtensionFileReader : IFileReader
    {
        private readonly IReadOnlyList<IFileFormatReader> readers;

        public ExtensionFileReader(IEnumerable<IFileFormatReader> readers) =>
            this.readers = readers.ToList();

        public string Read(string filePath)
        {
            var extension = Path.GetExtension(filePath);

            var reader = readers.FirstOrDefault(candidate =>
                    candidate.SupportedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                ?? throw new NotSupportedException(
                    $"Формат файла '{extension}' не поддерживается. " +
                    $"Поддерживаются: {string.Join(", ", readers.SelectMany(r => r.SupportedExtensions))}.");

            return reader.Read(filePath);
        }
    }
}

