using System.Collections.Specialized;
using System.Drawing;

namespace FractalPainting.Homework.Interfaces;

public interface ITagsCloudLayouter
{
    IOrderedDictionary CountWords(IEnumerable<string> words);
    Size GetTagSize(string tag);
}