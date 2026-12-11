using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Words.Abstraction;

namespace TagsCloudVisualization.Words
{
    public class FrequencyCounter
    {
        public IReadOnlyList<WordFrequency> Count(IWordParse source, IWordProcessor processor, IWordFilter filter)
        {
            throw new NotImplementedException();
        }
    }
}
