using System;
using System.Collections.Generic;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Words
{
    internal class WordSourceResolver : IWordSourceResolver
    {
        private readonly IEnumerable<IWordSource> sources;

        public WordSourceResolver(IEnumerable<IWordSource> sources)
        {
            this.sources = sources;
        }

        public IWordSource Resolve(string extension)
        {
            throw new NotImplementedException();
        }
    }
}