namespace TagsCloudVisualization;

public class TagCloudRunner
{
    private readonly FileConverter converter;
    private readonly Visualizer visualizer;

    public TagCloudRunner(FileConverter converter, Visualizer visualizer)
    {
        this.converter = converter;
        this.visualizer = visualizer;
    }
    
    public void Run(TagCloudOptions options)
    {
        var words = converter.Convert(options.InputFile);
        visualizer.DrawCloud(words, options.OutputFile, options.ImageWidth, options.ImageHeight, options.TextColor, options.BackgroundColor, options.FontName);
    }
}
