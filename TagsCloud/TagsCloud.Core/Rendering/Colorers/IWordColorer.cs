using System.Drawing;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Rendering.Colorers;

public interface IWordColorer
{
    string Name { get; }
    IReadOnlyList<Color> GetColors(CloudLayout layout, CloudGenerationSettings settings);
}
