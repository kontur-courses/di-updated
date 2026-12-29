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
            this.sources = sources ?? throw new ArgumentNullException();
        }

        public IWordSource Resolve(string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
                throw new ArgumentException("Extension must be non-empty");

            var source = sources.FirstOrDefault(s => s.CanHandle(extension));
            if (source is null)
                throw new NotSupportedException("No word source for extension");

            return source;
        }
    }
}