using Zenject;

namespace TagsCloudContainer.ConsoleClient;

public sealed class ConsoleClientInstaller : Installer<ConsoleClientInstaller>
{
    public override void InstallBindings()
    {
        BindOptionsConverter();
        BindConsoleClient();
    }

    private void BindOptionsConverter()
    {
        Container
            .Bind<OptionsConverter>()
            .AsSingle();
    }

    private void BindConsoleClient()
    {
        Container
            .Bind<ConsoleClient>()
            .AsSingle();
    }
}
