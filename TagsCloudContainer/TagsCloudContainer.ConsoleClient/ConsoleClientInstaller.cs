using Zenject;

namespace TagsCloudContainer.ConsoleClient;

public sealed class ConsoleClientInstaller : Installer<ConsoleClientInstaller>
{
    public override void InstallBindings()
    {
        Container.Bind<OptionsConverter>().AsSingle();
        Container.Bind<ConsoleClient>().AsSingle();
    }
}
