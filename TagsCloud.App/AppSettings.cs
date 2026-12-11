using SixLabors.ImageSharp;
using TagsCloud.Rendering;
using TagsCloud.Text.MorphAnalysis;

namespace TagsCloud.App;

public record AppSettings(
    string CloudShape,
    TagSettings Tag,
    ImageSettings Image,
    IReadOnlyList<PartOfSpeech> AllowedWordClasses,
    string ColorScheme,
    Color TagColor);