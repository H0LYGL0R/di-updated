namespace TagsCloudContainer.Core.TextReading;

public sealed class TextReaderSelector
{
    private readonly IReadOnlyList<ITextReader> readers;

    public TextReaderSelector(IEnumerable<ITextReader> readers)
    {
        ArgumentNullException.ThrowIfNull(readers);

        this.readers = readers.ToList();
    }

    public ITextReader Select(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        return readers.SingleOrDefault(reader => reader.CanRead(filePath))
            ?? throw new NotSupportedException($"No text reader supports file '{filePath}'");
    }
}
