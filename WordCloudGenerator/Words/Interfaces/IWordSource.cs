using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Words.Interfaces
{
    public interface IWordSource
    {
        bool CanHandle(string extension);
        IEnumerable<string> ReadWords(string path);
    }
}
