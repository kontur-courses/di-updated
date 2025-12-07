using TagCloud.Abstractions;
using TagCloud.Abstractions.Generic;

namespace TagCloud.Implementations;

public class DocxStopWordsTxtProvider() : TxtProviderBase<IStopWordsProvider>(".docx")
{
    protected override IStopWordsProvider CreateProvider(string filePath) =>
        new DocxStopWordsProvider(filePath);
}