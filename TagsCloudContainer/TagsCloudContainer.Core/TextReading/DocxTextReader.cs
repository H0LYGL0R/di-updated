using System.Text;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace TagsCloudContainer.Core.TextReading;

public sealed class DocxTextReader : ITextReader
{
    private const string Extension = ".docx";

    public bool CanRead(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        return string.Equals(Path.GetExtension(filePath), Extension, StringComparison.OrdinalIgnoreCase);
    }

    public IEnumerable<string> ReadWords(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"File '{filePath}' not found", filePath);

        using var document = WordprocessingDocument.Open(filePath, false);
        var body = document.MainDocumentPart?.Document?.Body
            ?? throw new InvalidDataException($"File '{filePath}' hasn't got document body");

        return body
            .Descendants<Paragraph>()
            .SelectMany(ReadLines)
            .ToList();
    }

    private static IEnumerable<string> ReadLines(Paragraph paragraph)
    {
        var line = new StringBuilder();
        foreach (var element in paragraph.Descendants())
        {
            if (element is Text text)
                line.Append(text.Text);
            else if (element is Break or CarriageReturn)
            {
                yield return line.ToString();
                
                line.Clear();
            }
        }

        yield return line.ToString();
    }
}
