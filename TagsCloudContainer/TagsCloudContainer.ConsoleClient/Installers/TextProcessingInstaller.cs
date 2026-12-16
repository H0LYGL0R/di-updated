using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.TextReading;
using Zenject;

namespace TagsCloudContainer.ConsoleClient.Installers;

public sealed class TextProcessingInstaller : Installer<TextProcessingInstaller>
{
    public override void InstallBindings()
    {
        BindTxtTextReader();
        BindDocxTextReader();
        BindTextReaderSelector();

        BindTrimNormalizer();
        BindLowerCaseNormalizer();

        BindEmptyWordFilter();
        BindBoringWordsFilter();
        BindExcludedWordsFilter();

        BindWordPreprocessor();
        BindWordFrequencyCounter();
    }

    private void BindTxtTextReader()
    {
        Container
            .Bind<ITextReader>()
            .To<TxtTextReader>()
            .AsSingle();
    }

    private void BindDocxTextReader()
    {
        Container
            .Bind<ITextReader>()
            .To<DocxTextReader>()
            .AsSingle();
    }

    private void BindTextReaderSelector()
    {
        Container
            .Bind<TextReaderSelector>()
            .AsSingle();
    }

    private void BindTrimNormalizer()
    {
        Container
            .Bind<IWordNormalizer>()
            .To<TrimNormalizer>()
            .AsSingle();
    }

    private void BindLowerCaseNormalizer()
    {
        Container
            .Bind<IWordNormalizer>()
            .To<LowerCaseNormalizer>()
            .AsSingle();
    }

    private void BindEmptyWordFilter()
    {
        Container
            .Bind<IWordFilter>()
            .To<EmptyWordFilter>()
            .AsSingle();
    }

    private void BindBoringWordsFilter()
    {
        Container
            .Bind<IWordFilter>()
            .To<BoringWordsFilter>()
            .AsSingle();
    }

    private void BindExcludedWordsFilter()
    {
        Container
            .Bind<IWordFilter>()
            .To<ExcludedWordsFilter>()
            .AsSingle();
    }

    private void BindWordPreprocessor()
    {
        Container
            .Bind<WordPreprocessor>()
            .AsSingle();
    }

    private void BindWordFrequencyCounter()
    {
        Container
            .Bind<IWordFrequencyCounter>()
            .To<WordFrequencyCounter>()
            .AsSingle();
    }
}
