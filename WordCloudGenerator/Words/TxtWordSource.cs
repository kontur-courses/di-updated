using System;
using System.Collections.Generic;
using System.IO;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Words
{
    internal class TxtWordSource : IWordSource
    {
        public bool CanHandle(string extension)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<string> ReadWords(string path)
        {
            throw new NotImplementedException();
        }
    }
}