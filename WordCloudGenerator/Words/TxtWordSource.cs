using System;
using System.Collections.Generic;
using System.IO;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Words
{
    internal class TxtWordSource : IWordSource
    {
        public bool CanHandle(string extension) 
            => string.Equals(extension, ".txt", StringComparison.OrdinalIgnoreCase);

        public IEnumerable<string> ReadWords(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Path must be non-empty");
            if (!File.Exists(path))
                throw new FileNotFoundException($"Source file not found");

            return File.ReadAllLines(path);
        }
    }
}