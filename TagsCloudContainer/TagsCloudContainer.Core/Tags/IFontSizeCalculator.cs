using TagsCloudContainer.Core.Frequencies;

namespace TagsCloudContainer.Core.Tags;

public interface IFontSizeCalculator
{
    float Calculate(int frequency, FrequencyRange range, FontSettings settings);
}
