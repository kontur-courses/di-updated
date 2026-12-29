using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Words.Interfaces
{
    public interface IWordSourceResolver
    {
        IWordSource Resolve(string extension);
    }
}
