using System.Drawing;
using TagsCloudContainer.Models;

namespace TagsCloudContainer.Abstractions;

public interface IWordSizeCalculator
{
    public SizedWord[] CalculateWordsSizes(FontSizedWord[] fontSizedWords, string fontFamily);
}
