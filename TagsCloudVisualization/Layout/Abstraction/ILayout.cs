using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Layout.Abstraction
{
    public interface ILayout
    {
        IReadOnlyList<PlacedWord> Arrange(IReadOnlyList<WordWithSize> words, LayoutOptions options);
    }
}
