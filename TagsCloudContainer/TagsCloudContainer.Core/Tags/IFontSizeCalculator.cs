using TagsCloudContainer.Core.Frequencies;

namespace TagsCloudContainer.Core.Tags;

public interface IFontSizeCalculator
{
    string ScaleName { get; }

    float Calculate(int frequency, FrequencyRange range, FontSettings settings);
}
