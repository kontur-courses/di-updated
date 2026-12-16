using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudService.Abstractions;

public interface IFontSizeCalculator
{
    public FontSizedWord[] CalculateWordsFonts(Dictionary<string, int> wordsDictionary, int minFontSize, int maxFontSize);
}
