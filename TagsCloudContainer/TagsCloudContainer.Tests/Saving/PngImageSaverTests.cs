using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Saving;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Tests.Saving;

[TestFixture]
public class PngImageSaverTests
{
    private readonly PngImageSaver saver = new(new BitmapCloudRenderer(new ColorSchemeSelector([new CyclicColorScheme()])));
    private string filePath = null!;

    [SetUp]
    public void SetUp()
    {
        filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");
    }

    [TearDown]
    public void TearDown()
    {
        File.Delete(filePath);
    }

    [Test]
    public void Save_ShouldWritePngWithSameSizeAndPixels_Test()
    {
        var settings = new RenderSettings(new Size(30, 20), Color.Red, [Color.Black], CyclicColorScheme.SchemeName);
        saver.Save([], FontSettings.Default, settings, filePath);

        using var saved = new Bitmap(filePath);
        saved.RawFormat
            .Should()
            .Be(ImageFormat.Png);
        saved.Size
            .Should()
            .Be(new Size(30, 20));
        saved
            .GetPixel(5, 7)
            .Should()
            .Be(Color.FromArgb(Color.Red.ToArgb()));
    }

    [Test]
    public void Save_ShouldThrow_WhenDirectoryDoesNotExist_Test()
    {
        var directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

        var save = () => saver.Save([], FontSettings.Default, RenderSettings.Default, Path.Combine(directory, "cloud.png"));

        save
            .Should()
            .Throw<DirectoryNotFoundException>()
            .WithMessage($"Directory '{directory}' not found");
    }
}
