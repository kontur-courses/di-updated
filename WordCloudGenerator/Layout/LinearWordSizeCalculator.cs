using System;
using System.Linq;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using WordCloudGenerator.Layout.Interfaces;
using WordCloudGenerator.Rendering;
using WordCloudGenerator.Words;

namespace WordCloudGenerator.Layout
{
    internal class LinearWordSizeCalculator : IWordSizeCalculator
    {
        private const float extraPadding = 4f;

        public WordSize Calculate(Word word, int maxFrequency, FontSettings font)
        {
            if (word is null)
                throw new ArgumentNullException();
            if (font is null)
                throw new ArgumentNullException();
            if (maxFrequency <= 0)
                throw new ArgumentException("maxFrequency must be positive");

            var fontSize = CalculateFontSize(word.Frequency, maxFrequency, font);
            var size = MeasureSize(word.Text, fontSize, font.Family);
            return new WordSize(size, fontSize);
        }

        private static float CalculateFontSize(int frequency, int maxFrequency, FontSettings font)
        {
            if (maxFrequency <= 1)
                return font.MaxSize;

            var t = (float)(frequency - 1) / (maxFrequency - 1);
            t = Math.Clamp(t, 0f, 1f);
            return font.MinSize + (font.MaxSize - font.MinSize) * t;
        }

        private static SizeF MeasureSize(string text, float fontSize, string familyName)
        {
            var family = ResolveFontFamily(familyName);
            var font = family.CreateFont(fontSize);
            var options = new TextOptions(font);
            var bounds = TextMeasurer.Measure(text, options);
            var width = bounds.Bounds.Width + extraPadding;
            var height = fontSize * 1.4f + extraPadding;
            return new SizeF(width, height);
        }

        private static FontFamily ResolveFontFamily(string familyName)
        {
            if (!string.IsNullOrWhiteSpace(familyName)
                && SystemFonts.TryGet(familyName, out var family))
                return family;

            return SystemFonts.Families.First();
        }
    }
}