using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Building.Interfaces
{
    public interface IWordCloudBuilder
    {
        IReadOnlyList<WordLayout> Build(WordCloudSettings settings);
    }
}
