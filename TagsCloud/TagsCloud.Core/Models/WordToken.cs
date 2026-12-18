namespace TagsCloud.Core.Models;

public sealed record WordToken(
    string Value,
    PartOfSpeech PartOfSpeech = PartOfSpeech.Unknown);
