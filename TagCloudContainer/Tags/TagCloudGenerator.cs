using System.Drawing;

namespace TagCloudContainer;

public class TagCloudGenerator
{
    private readonly TagCloudSettings _settings;
    private readonly IFileReader _fileReader;
    private readonly IWordProcessor _wordProcessor;
    private readonly IWordFrequencyAnalyzer _frequencyAnalyzer;
    private readonly ICloudLayouter _layouter;
    private readonly ICloudVisualizer _visualizer;
    private readonly IPalette _palette;
    private readonly IFontSizeStrategy _fontSizeStrategy;
    private readonly ITextMeasurer _textMeasurer;

    public TagCloudGenerator(
        TagCloudSettings settings,
        IFileReader fileReader,
        IWordProcessor wordProcessor,
        IWordFrequencyAnalyzer frequencyAnalyzer,
        ICloudLayouter layouter,
        ICloudVisualizer visualizer,
        IPalette palette,
        IFontSizeStrategy fontSizeStrategy,
        ITextMeasurer textMeasurer)
    {
        _settings = settings;
        _fileReader = fileReader;
        _wordProcessor = wordProcessor;
        _frequencyAnalyzer = frequencyAnalyzer;
        _layouter = layouter;
        _visualizer = visualizer;
        _palette = palette;
        _fontSizeStrategy = fontSizeStrategy;
        _textMeasurer = textMeasurer;
    }

    public void Generate()
    {
        var rawWords = _fileReader.ReadAllWords(_settings.InputFilePath);
        var processedWords = _wordProcessor.Process(rawWords);

        var frequencies = _frequencyAnalyzer.GetFrequencies(processedWords);
        if (frequencies.Count == 0)
            return;

        var tags = new List<Tag>();
        
        if (_palette is GradientPalette gradient)
            gradient.SetMaxFrequency(frequencies.Values.Max());

        foreach (var pair in frequencies.OrderByDescending(p => p.Value))
        {
            var word = pair.Key;
            var frequency = pair.Value;

            var fontSize = _fontSizeStrategy.GetFontSize(frequency);

            var size = _textMeasurer.Measure(word, fontSize);

            var rectangle = _layouter.PutNextRectangle(size);
            var color = _palette.GetColor(word, frequency);

            tags.Add(new Tag(
                Word: word,
                FontSize: fontSize,
                Rectangle: rectangle,
                Color: color
            ));
        }

        var bounds = CalculateBoundingBox(tags);

        var padding = 20;

        _settings.ImageWidth  = bounds.Width  + padding * 2;
        _settings.ImageHeight = bounds.Height + padding * 2;

        var offset = new Point(
            -bounds.Left + padding,
            -bounds.Top + padding
        );

        var shiftedTags = ShiftTags(tags, offset);

        _visualizer.Render(shiftedTags, _settings);
    }


    private static Size EstimateSize(string word, int fontSize)
    {
        var width = word.Length * fontSize;
        var height = fontSize + 4;

        return new Size(width, height);
    }
    
    public static Rectangle CalculateBoundingBox(IEnumerable<Tag> tags)
    {
        var rectangles = tags.Select(t => t.Rectangle).ToList();

        var left   = rectangles.Min(r => r.Left);
        var top    = rectangles.Min(r => r.Top);
        var right  = rectangles.Max(r => r.Right);
        var bottom = rectangles.Max(r => r.Bottom);

        return Rectangle.FromLTRB(left, top, right, bottom);
    }

    public static List<Tag> ShiftTags(
        IEnumerable<Tag> tags,
        Point offset)
    {
        return tags
            .Select(t => t with
            {
                Rectangle = new Rectangle(
                    new Point(
                        t.Rectangle.X + offset.X,
                        t.Rectangle.Y + offset.Y
                    ),
                    t.Rectangle.Size)
            })
            .ToList();
    }

}
