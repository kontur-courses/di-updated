namespace TagsCloud.Core.Models;

public sealed record WeightedWord(
    string Word,
    int Frequency,
    float FontSize);
