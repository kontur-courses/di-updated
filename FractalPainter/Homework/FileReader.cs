using FractalPainting.Homework.Interfaces;

namespace FractalPainting.Homework;
public class FileReader : IFileReader
{
    public IEnumerable<string> ReadLines(string filePath)
    {
        using var reader = new StreamReader(filePath);
        var line = reader.ReadLine();
        while (line != null)
        {
            yield return line;
            line = reader.ReadLine();
        }
    }
}
