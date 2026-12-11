using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure.FileReaders;

public class TxtFileReader : IFileReader
{
    public string[] ReadLines(string path)
    {
        return File.ReadAllLines(path);
    }
}