using FractalPainting.Homework;
using FractalPainting.Homework.Interfaces;
using Pure.DI;

namespace FractalPainting;

internal class Program
{
    internal static void Main()
    {
        var config = DI.Setup(nameof(Composition));

        config.Bind<IFileReader>().As(Lifetime.Singleton).To<FileReader>();
        config.Bind<IWordsProcessor>().As(Lifetime.Singleton).To<WordsProcessor>();
        // ...

        config.Root<Program>("Root");

        //Composition.Root
    }
}