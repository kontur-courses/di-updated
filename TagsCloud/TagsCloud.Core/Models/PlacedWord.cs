using System.Drawing;

namespace TagsCloud.Core.Models;

public sealed record PlacedWord(
    string Word,
    int Frequency,
    float FontSize,
    Rectangle Bounds);
