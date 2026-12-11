using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Words.Abstraction;

namespace TagsCloudVisualization.Words
{
    public class WordsFilter : IWordFilter
    {
        private readonly IReadOnlySet<string> stopWords;

        public WordsFilter(IReadOnlySet<string> stopWords) => this.stopWords = stopWords;

        public bool IsKeep(string word) => !stopWords.Contains(word);
    }
}
