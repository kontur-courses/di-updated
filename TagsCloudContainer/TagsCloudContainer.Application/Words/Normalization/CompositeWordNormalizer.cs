using System;
using System.Collections.Generic;
using System.Linq;
using TagsCloudContainer.Application.Words;

namespace TagsCloudContainer.Application.Words.Normalization;

public sealed class CompositeWordNormalizer : IWordNormalizer
{
    private readonly IWordNormalizer[] normalizers;

    public CompositeWordNormalizer(IEnumerable<IWordNormalizer> normalizers)
    {
        ArgumentNullException.ThrowIfNull(normalizers);
        this.normalizers = normalizers.ToArray();
    }

    public string Normalize(string word)
    {
        return normalizers.Aggregate(
            word,
            (current, normalizer) => normalizer.Normalize(current));
    }
}