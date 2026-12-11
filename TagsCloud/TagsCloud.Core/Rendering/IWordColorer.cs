using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering;

public interface IWordColorer
{
    string Name { get; }
    Color GetColor(PlacedWord word, CloudLayout layout, CloudGenerationSettings settings);
}
