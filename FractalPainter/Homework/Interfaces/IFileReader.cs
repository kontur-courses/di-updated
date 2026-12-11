namespace FractalPainting.Homework.Interfaces;

public interface IFileReader
{
    public IEnumerable<string> ReadLines(string filePath);
}