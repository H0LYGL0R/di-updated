using TagsCloudContainer.Core.Generation;
using Zenject;

namespace TagsCloudContainer.ConsoleClient.Installers;

public sealed class TagCloudInstaller : Installer<TagCloudInstaller>
{
    public override void InstallBindings()
    {
        TextProcessingInstaller.Install(Container);
        LayoutInstaller.Install(Container);
        RenderingInstaller.Install(Container);

        BindTagCloudGenerator();
    }

    private void BindTagCloudGenerator()
    {
        Container
            .Bind<ITagCloudGenerator>()
            .To<TagCloudGenerator>()
            .AsSingle();
    }
}
