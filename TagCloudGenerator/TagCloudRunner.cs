namespace TagsCloudVisualization;

public class TagCloudRunner
{
    private readonly FileConverter converter;
    private readonly IPointGeneratorFactory generatorFactory;

    public TagCloudRunner(FileConverter converter, IPointGeneratorFactory generatorFactory)
    {
        this.converter = converter;
        this.generatorFactory = generatorFactory;
    }

    public void Run(TagCloudOptions options)
    {
        var words = converter.Convert(options.InputFile);

        var generator = generatorFactory.Create(options.PointGenerator);
        var layouter = new CircularCloudLayouter(generator);
        var visualizer = new Visualizer(layouter);

        visualizer.DrawCloud(words, options.OutputFile, options.ImageWidth, options.ImageHeight, options.TextColor, options.BackgroundColor, options.FontName);
    }
}
