namespace TagCloudContainer;

public class TxtFileReader : IFileReader
{
    public IEnumerable<string> ReadAllWords(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}");

        return File.ReadAllLines(filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line));
    }
}