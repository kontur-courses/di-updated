using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;

namespace TagCloud.Implementations;

public class TxtStopWordsTxtProvider() : TxtProviderBase<IStopWordsProvider>(".txt")
{
    protected override IStopWordsProvider CreateProvider(string filePath)
    {
        return new TxtStopWordsProvider(filePath);
    }
}