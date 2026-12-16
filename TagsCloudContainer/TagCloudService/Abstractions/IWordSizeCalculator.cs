using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudService.Abstractions;

public interface IWordSizeCalculator
{
    public SizedWord[] CalculateWordsSizes(FontSizedWord[] fontSizedWords, string fontFamily);
}
