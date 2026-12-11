using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization.Words.Abstraction
{
    public interface IWordFilter
    {
        bool IsKeep(string word);
    }
}
