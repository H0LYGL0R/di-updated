namespace TagsCloudContainer.Core.Generation;

public sealed record TagCloudRequest
{
    public string InputPath { get; }
    public string? ExcludedWordsPath { get; }
    public string OutputPath { get; }
    public TagCloudSettings Settings { get; }

    public TagCloudRequest(string inputPath, string outputPath, TagCloudSettings settings,
        string? excludedWordsPath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);
        ArgumentNullException.ThrowIfNull(settings);

        InputPath = inputPath;
        ExcludedWordsPath = excludedWordsPath;
        OutputPath = outputPath;
        Settings = settings;
    }
}
