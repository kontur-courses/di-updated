using System;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Words
{
    internal class LowercaseProcessor : IWordProcessor
    {
        public string Process(string word) 
            => word?.ToLowerInvariant() ?? string.Empty;
    }
}