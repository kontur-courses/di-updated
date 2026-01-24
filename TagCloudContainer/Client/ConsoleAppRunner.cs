namespace TagCloudContainer;

public class ConsoleAppRunner : IApplicationRunner
{
    private readonly TagCloudGenerator _generator;

    public ConsoleAppRunner(TagCloudGenerator generator)
    {
        _generator = generator;
    }

    public void Run()
    {
        try
        {
            _generator.Generate();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка при выполнении: {ex.Message}");
            Console.ResetColor();
        }
    }
}