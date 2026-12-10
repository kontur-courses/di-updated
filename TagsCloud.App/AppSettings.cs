using SixLabors.ImageSharp;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.App;

public record AppSettings(
    string Font,
    int MinFontSize,
    int MaxFontSize,
    IReadOnlyList<WordClass> AllowedWordClasses,
    string ColorScheme,
    Color Background,
    Color TagColor,
    int ImagePadding);