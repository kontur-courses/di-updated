using Autofac;
using FractalPainting.Domain.Layout;

namespace FractalPainting;

public static class Program
{
    public static void Main(string[] args)
    {
        const string fileName = "input.txt";
        var filesDirectory = Path.Combine(
            AppContext.BaseDirectory,
            "TestData"
        );
        var filePath = Path.Combine(filesDirectory, fileName);
        var builder = new ContainerBuilder();
        builder.RegisterModule<AppModule>();
        using var container = builder.Build();
        
        var renderer = container.Resolve<WordTagCloudRenderer>();
        renderer.Draw(
            outputImagePath: "word-cloud.png",
            inputWordsPath: filePath
        );
    }
}