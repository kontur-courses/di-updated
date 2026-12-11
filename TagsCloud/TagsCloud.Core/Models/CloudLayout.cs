using System.Drawing;

namespace TagsCloud.Core.Models;

public sealed record CloudLayout(
    IReadOnlyList<PlacedWord> Words,
    Rectangle BoundingBox);
