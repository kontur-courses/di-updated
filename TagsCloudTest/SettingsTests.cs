using System.Drawing;

namespace TagsCloudTest
{
    internal static class TestSettings
    {
        public static AppSettings Create(
            Size? imageSize = null,
            float minFontSize = 10,
            float maxFontSize = 50) =>
            new(
                InputPath: "input.txt",
                OutputPath: "output.png",
                ImageSize: imageSize ?? new Size(300, 200),
                FontFamily: "Arial",
                MinFontSize: minFontSize,
                MaxFontSize: maxFontSize,
                BackgroundColor: Color.White);
    }
}
