using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization
{
    public record Settings
    {
        public required string InputPath { get; init; }
        public required string OutputPath { get; init; }
        public Size ImageSize { get; init; } = new(800, 600);
        public SKColor BackgroundColor { get; init; } = SKColors.White;
        public string FontFamily { get; init; } = "Arial";
        public int MinFontSize { get; init; } = 16;
        public int MaxFontSize { get; init; } = 64;
        public int Indent { get; init; } = 2;
        public string Layout { get; init; } = "circular";
        public string ColorScheme { get; init; } = "random";
        public string Format { get; init; } = "png";
    }
}
