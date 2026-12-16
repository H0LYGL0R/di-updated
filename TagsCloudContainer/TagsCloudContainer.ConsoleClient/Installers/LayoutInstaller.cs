using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Tags;
using Zenject;

namespace TagsCloudContainer.ConsoleClient.Installers;

public sealed class LayoutInstaller : Installer<LayoutInstaller>
{
    public override void InstallBindings()
    {
        BindCircularCloudLayouterFactory();
        BindRowsCloudLayouterFactory();
        BindCloudLayouterFactorySelector();

        BindLinearFontSizeCalculator();
        BindLogarithmFontSizeCalculator();
        BindFontSizeCalculatorSelector();

        BindGraphicsWordMeasurer();
        BindTagsBuilder();
    }

    private void BindCircularCloudLayouterFactory()
    {
        Container
            .Bind<ICloudLayouterFactory>()
            .To<CircularCloudLayouterFactory>()
            .AsSingle();
    }

    private void BindRowsCloudLayouterFactory()
    {
        Container
            .Bind<ICloudLayouterFactory>()
            .To<RowsCloudLayouterFactory>()
            .AsSingle();
    }

    private void BindCloudLayouterFactorySelector()
    {
        Container
            .Bind<CloudLayouterFactorySelector>()
            .AsSingle();
    }

    private void BindLinearFontSizeCalculator()
    {
        Container
            .Bind<IFontSizeCalculator>()
            .To<LinearFontSizeCalculator>()
            .AsSingle();
    }

    private void BindLogarithmFontSizeCalculator()
    {
        Container
            .Bind<IFontSizeCalculator>()
            .To<LogarithmFontSizeCalculator>()
            .AsSingle();
    }

    private void BindFontSizeCalculatorSelector()
    {
        Container
            .Bind<FontSizeCalculatorSelector>()
            .AsSingle();
    }

    private void BindGraphicsWordMeasurer()
    {
        Container
            .Bind<IWordMeasurer>()
            .To<GraphicsWordMeasurer>()
            .AsSingle();
    }

    private void BindTagsBuilder()
    {
        Container
            .Bind<TagsBuilder>()
            .AsSingle();
    }
}
