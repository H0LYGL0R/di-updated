using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.TextReading;

namespace TagsCloudContainer.Tests.TextReading;

[TestFixture]
public class DocxTextReaderTests
{
    private readonly DocxTextReader reader = new();
    private string filePath = null!;

    [SetUp]
    public void SetUp()
    {
        filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.docx");
    }

    [TearDown]
    public void TearDown()
    {
        File.Delete(filePath);
    }

    [Test]
    public void ReadWords_ShouldReturnParagraphsInOriginalOrderAndCase_Test()
    {
        CreateDocument("Облако", "тегов", "ОБЛАКО");

        reader
            .ReadWords(filePath)
            .Should()
            .Equal("Облако", "тегов", "ОБЛАКО");
    }

    [Test]
    public void ReadWords_ShouldThrow_WhenFileDoesNotExist_Test()
    {
        var read = () => reader.ReadWords(filePath);

        read
            .Should()
            .Throw<FileNotFoundException>()
            .WithMessage($"File '{filePath}' not found");
    }

    [Test]
    public void ReadWords_ShouldSplitLinesWithinParagraph_Test()
    {
        var paragraph = new Paragraph(
            new Run(new Text("cl")),
            new Run(new Text("oud"), new Break(), new Text("tag"), new CarriageReturn(), new Text("word")));
        CreateDocument(paragraph);

        reader.ReadWords(filePath)
            .Should()
            .Equal("cloud", "tag", "word");
    }

    private void CreateDocument(params string[] lines)
    {
        CreateDocument(lines.Select(line => new Paragraph(new Run(new Text(line)))).ToArray());
    }

    private void CreateDocument(params Paragraph[] paragraphs)
    {
        using var document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
        var mainPart = document.AddMainDocumentPart();
        mainPart.Document = new Document(new Body(paragraphs));
    }
}
