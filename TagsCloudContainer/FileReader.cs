using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer;

public class FileReader : IFileReader
{
    public FileStream ReadFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Путь к файлу не может быть пустым.");
        }

        try
        {
            return new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        }
        catch (Exception ex)
        {
            throw new FileNotFoundException("Не удалось открыть введёный файл: " + ex.Message);
        }
    }
}
