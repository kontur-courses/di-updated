using TagsCloudContainer.Core.Installers;
using Zenject;

namespace TagsCloudContainer.ConsoleClient;

public static class Program
{
    public static int Main(string[] args)
    {
        var container = new DiContainer();
        
        TagCloudInstaller.Install(container);
        
        ConsoleClientInstaller.Install(container);

        return container
            .Resolve<ConsoleClient>()
            .Run(args, Console.Out, Console.Error);
    }
}
