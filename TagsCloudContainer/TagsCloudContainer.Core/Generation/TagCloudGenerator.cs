using TagsCloudContainer.Core.Frequencies;
using TagsCloudContainer.Core.Preprocessing;
using TagsCloudContainer.Core.Saving;
using TagsCloudContainer.Core.Tags;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.Core.Generation;

public sealed class TagCloudGenerator(
    TextReaderSelector textReaderSelector,
    WordPreprocessor wordPreprocessor,
    IWordFrequencyCounter frequencyCounter,
    TagsBuilder tagsBuilder,
    ImageSaverSelector imageSaverSelector) : ITagCloudGenerator
{
    public void Generate(TagCloudRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var saver = imageSaverSelector.Select(request.OutputPath);
        var settings = request.Settings;
        var preprocessing = LoadExclusions(settings.Preprocessing, request.ExcludedWordsPath);
        var words = wordPreprocessor.Preprocess(ReadWords(request.InputPath), preprocessing);
        var frequencies = frequencyCounter
            .Count(words)
            .Take(preprocessing.MaxWordsCount)
            .ToList();

        if (frequencies.Count == 0)
            throw new InvalidOperationException(
                $"File '{request.InputPath}' hasn't got words left after preprocessing");

        var tags = tagsBuilder.Build(frequencies, settings.Font, settings.Layout);
        saver.Save(tags, settings.Font, settings.Render, request.OutputPath);
    }

    private PreprocessingSettings LoadExclusions(PreprocessingSettings settings, string? path)
    {
        if (path is null)
            return settings;

        var excludedWords = ReadWords(path)
            .Select(word => word.Trim())
            .Where(word => word.Length > 0);

        return new PreprocessingSettings(settings.ExcludedWords.Concat(excludedWords), settings.MaxWordsCount);
    }

    private IEnumerable<string> ReadWords(string path) => textReaderSelector.Select(path).ReadWords(path);
}
