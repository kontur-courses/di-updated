using System;
using TagsCloudContainer.Abstractions;

namespace TagsCloudContainer.FileReaders;

public class TxtFileParser : IFileParser
{
    private static readonly HashSet<string> SupportedFileTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".txt" };

    public bool CanParse(FileStream filePath)
    {
        return SupportedFileTypes.Contains(Path.GetExtension(filePath.Name));
    }

    public string[] ParseFileWithWords(FileStream fileStream)
    {
        using var reader = new StreamReader(fileStream);
        var words = new List<string>();
        string? line;
        while ((line = reader.ReadLine()) is not null)
            words.Add(line.Trim().ToLowerInvariant());

        return words.ToArray();
    }
}
