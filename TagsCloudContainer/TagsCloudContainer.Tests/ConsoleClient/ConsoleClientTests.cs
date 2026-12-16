using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.ConsoleClient;
using Client = TagsCloudContainer.ConsoleClient.ConsoleClient;

namespace TagsCloudContainer.Tests.ConsoleClient;

[TestFixture]
public class ConsoleClientTests
{
    private StringWriter output = null!;
    private StringWriter error = null!;
    private string directory = null!;
    private string inputPath = null!;
    private string outputPath = null!;

    [SetUp]
    public void SetUp()
    {
        output = new StringWriter();
        error = new StringWriter();
        directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(directory);
        inputPath = Path.Combine(directory, "words.txt");
        outputPath = Path.Combine(directory, "cloud.png");
        File.WriteAllLines(inputPath, ["облако", "облако", "тег", "слово"]);
    }

    [TearDown]
    public void TearDown()
    {
        output.Dispose();
        error.Dispose();
        Directory.Delete(directory, recursive: true);
    }

    [Test]
    public void Run_ShouldSaveCloudAndReportPath_WhenArgumentsAreValid_Test()
    {
        var exitCode = Program.Run(["-i", inputPath, "-o", outputPath, "--width", "300", "--height", "200"], output, error);

        exitCode
            .Should()
            .Be(Client.SuccessExitCode);
        output
            .ToString()
            .Should()
            .Contain(outputPath);
        using var image = new Bitmap(outputPath);
        image.Size
            .Should()
            .Be(new Size(300, 200));
    }

    [Test]
    public void Run_ShouldFail_WhenAllWordsIncludingSingleLettersAreExcluded_Test()
    {
        File.WriteAllLines(inputPath, ["x", "cloud"]);
        var exclusions = Path.Combine(directory, "exclude.txt");
        File.WriteAllLines(exclusions, [" X ", "", "CLOUD"]);

        var exitCode = Program.Run(["-i", inputPath, "-o", outputPath, "--exclude", exclusions], output, error);

        exitCode
            .Should()
            .Be(Client.FailureExitCode);
        error.ToString()
            .Should()
            .Contain("words left after preprocessing");
        File.Exists(outputPath)
            .Should()
            .BeFalse();
    }

    [Test]
    public void Run_ShouldFail_WhenRequiredArgumentIsMissing_Test()
    {
        var exitCode = Program.Run(["-o", outputPath], output, error);

        exitCode
            .Should()
            .Be(Client.FailureExitCode);
        error
            .ToString()
            .Should()
            .Contain("input");
    }

    [Test]
    public void Run_ShouldFailWithMessage_WhenColorIsUnknown_Test()
    {
        var exitCode = Program.Run(["-i", inputPath, "-o", outputPath, "--colors", "Redd"], output, error);

        exitCode
            .Should()
            .Be(Client.FailureExitCode);
        error
            .ToString()
            .Should()
            .Contain("Unknown color 'Redd'");
        File.Exists(outputPath)
            .Should()
            .BeFalse();
    }
}
