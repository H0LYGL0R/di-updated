using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Saving;
using TagsCloudContainer.Core.Tags;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.Core.Generation;

public sealed class TagCloudGenerator : ITagCloudGenerator
{
    private readonly TextReaderSelector textReaderSelector;
    private readonly WordPreprocessor wordPreprocessor;
    private readonly IWordFrequencyCounter frequencyCounter;
    private readonly TagsBuilder tagsBuilder;
    private readonly ICloudRenderer renderer;
    private readonly ImageSaverSelector imageSaverSelector;

    public TagCloudGenerator(TextReaderSelector textReaderSelector, WordPreprocessor wordPreprocessor,
        IWordFrequencyCounter frequencyCounter, TagsBuilder tagsBuilder, ICloudRenderer renderer,
        ImageSaverSelector imageSaverSelector)
    {
        this.textReaderSelector = textReaderSelector;
        this.wordPreprocessor = wordPreprocessor;
        this.frequencyCounter = frequencyCounter;
        this.tagsBuilder = tagsBuilder;
        this.renderer = renderer;
        this.imageSaverSelector = imageSaverSelector;
    }

    public void Generate(TagCloudRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var frequencies = CountFrequencies(request, request.Settings);
        RenderAndSave(frequencies, request, request.Settings);
    }

    private IReadOnlyList<WordFrequency> CountFrequencies(TagCloudRequest request, TagCloudSettings settings)
    {
        var words = textReaderSelector
            .Select(request.InputPath)
            .ReadWords(request.InputPath);
        
        var preprocessed = wordPreprocessor.Preprocess(words, settings.Preprocessing);
        
        var frequencies = frequencyCounter
            .Count(preprocessed)
            .Take(settings.Preprocessing.MaxWordsCount)
            .ToList();
        
        if (frequencies.Count == 0)
            throw new InvalidOperationException(
                $"File '{request.InputPath}' hasn't got words left after preprocessing");

        return frequencies;
    }

    private void RenderAndSave(IReadOnlyList<WordFrequency> frequencies, TagCloudRequest request,
        TagCloudSettings settings)
    {
        var imageSaver = imageSaverSelector.Select(request.OutputPath);
        var tags = tagsBuilder.Build(frequencies, settings.Font, settings.Layout);
        using var image = renderer.Render(tags, settings.Font.FamilyName, settings.Render);
        imageSaver.Save(image, request.OutputPath);
    }
}
