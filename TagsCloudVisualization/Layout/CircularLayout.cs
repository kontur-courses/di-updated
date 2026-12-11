using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Layout.Abstraction;
using TagsCloudVisualization.Models;

namespace TagsCloudVisualization.Layout
{
    public class CircularLayout : ILayout
    {
        public IReadOnlyList<PlacedWord> Arrange(IReadOnlyList<WordWithSize> words, LayoutOptions options)
        {
            throw new NotImplementedException();
        }
    }
}
