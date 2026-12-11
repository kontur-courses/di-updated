using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Words.Abstraction;

namespace TagsCloudVisualization.Words
{
    public class TxtFileWordParse : IWordParse
    {
        private readonly string path;
        public TxtFileWordParse(string path) => this.path = path;

        public IEnumerable<string> Parse()
        {
            throw new NotImplementedException();
        }
    }
}
