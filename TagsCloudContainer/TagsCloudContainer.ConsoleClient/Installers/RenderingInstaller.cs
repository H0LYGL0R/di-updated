using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Saving;
using Zenject;

namespace TagsCloudContainer.ConsoleClient.Installers;

public sealed class RenderingInstaller : Installer<RenderingInstaller>
{
    public override void InstallBindings()
    {
        BindCyclicColorScheme();
        BindFrequencyColorScheme();
        BindGradientColorScheme();
        BindColorSchemeSelector();
        BindBitmapCloudRenderer();

        BindPngImageSaver();
        BindJpegImageSaver();
        BindBmpImageSaver();
        BindImageSaverSelector();
    }

    private void BindCyclicColorScheme()
    {
        Container
            .Bind<IColorScheme>()
            .To<CyclicColorScheme>()
            .AsSingle();
    }

    private void BindFrequencyColorScheme()
    {
        Container
            .Bind<IColorScheme>()
            .To<FrequencyColorScheme>()
            .AsSingle();
    }

    private void BindGradientColorScheme()
    {
        Container
            .Bind<IColorScheme>()
            .To<GradientColorScheme>()
            .AsSingle();
    }

    private void BindColorSchemeSelector()
    {
        Container
            .Bind<ColorSchemeSelector>()
            .AsSingle();
    }

    private void BindBitmapCloudRenderer()
    {
        Container
            .Bind<BitmapCloudRenderer>()
            .AsSingle();
    }

    private void BindPngImageSaver()
    {
        Container
            .Bind<IImageSaver>()
            .To<PngImageSaver>()
            .AsSingle();
    }

    private void BindJpegImageSaver()
    {
        Container
            .Bind<IImageSaver>()
            .To<JpegImageSaver>()
            .AsSingle();
    }

    private void BindBmpImageSaver()
    {
        Container
            .Bind<IImageSaver>()
            .To<BmpImageSaver>()
            .AsSingle();
    }

    private void BindImageSaverSelector()
    {
        Container
            .Bind<ImageSaverSelector>()
            .AsSingle();
    }
}
