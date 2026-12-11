using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Words.Abstraction;

namespace TagsCloudVisualization.Words
{
    public class LowercaseProcessor : IWordProcessor
    {
        public string Process(string word) => word.ToLowerInvariant();
    }
}
