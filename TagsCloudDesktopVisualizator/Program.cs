namespace TagsCloudDesktopVisualizator;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var composition = new Composition();
        var app = composition.App;
        app.Run();
    }
}