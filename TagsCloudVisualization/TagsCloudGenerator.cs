using Autofac.Features.Indexed;
using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Layout.Abstraction;
using TagsCloudVisualization.Models;
using TagsCloudVisualization.Render;
using TagsCloudVisualization.Render.Abstraction;
using TagsCloudVisualization.Words;
using TagsCloudVisualization.Words.Abstraction;

namespace TagsCloudVisualization
{
    public class TagsCloudGenerator
    {
        private readonly FrequencyCounter counter;
        private readonly IWordProcessor processor;
        private readonly IWordFilter filter;
        private readonly ISizeCalculator sizeCalculator;
        private readonly IWordParse sourseParse;
        private readonly IRender renderer;
        private readonly IIndex<string, ILayout> layouts;
        private readonly IIndex<string, IColorScheme> colorSchemes;
        private readonly IIndex<string, IImageFormat> formats;

        public TagsCloudGenerator(
            FrequencyCounter counter,
            IWordProcessor processor,
            IWordFilter filter,
            ISizeCalculator sizeCalculator,
            IWordParse sourseParse,
            IRender renderer,
            IIndex<string, ILayout> layouts,
            IIndex<string, IColorScheme> colorSchemes,
            IIndex<string, IImageFormat> formats)
        { }

        public void Generate(Settings settings)
        {
            var source = sourseParse.Parse();
            var frequencies = counter.Count(sourseParse, processor, filter);
            var words = sizeCalculator.Calculate(
                frequencies, settings.FontFamily, settings.MinFontSize, settings.MaxFontSize);

            var center = new Point(settings.ImageSize.Width / 2, settings.ImageSize.Height / 2);
            var layout = layouts[settings.Layout];
            var placed = layout.Arrange(words, new LayoutOptions(center, settings.Indent));

            var colors = colorSchemes[settings.ColorScheme];
            var format = formats[settings.Format];

            renderer.Render(placed, colors, format, settings.OutputPath);
        }
    }
}
