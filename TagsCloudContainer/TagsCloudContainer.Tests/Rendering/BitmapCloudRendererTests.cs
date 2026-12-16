using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Tests.Rendering;

[TestFixture]
public class BitmapCloudRendererTests
{
    private const string FontFamilyName = "Arial";

    private static readonly Color backgroundColor = Color.White;
    private static readonly Color wordColor = Color.FromArgb(255, 200, 0, 0);

    private readonly BitmapCloudRenderer renderer = new(new ColorSchemeSelector([new CyclicColorScheme()]));

    [Test]
    public void Render_ShouldDrawWordsWithPaletteColor_Test()
    {
        using var image = new Bitmap(300, 200);
        renderer.Render(image, [CreateTag(0, 0, 100)], FontFamilyName, CreateSettings(300, 200));

        GetPixels(image)
            .Should()
            .Contain(wordColor.ToArgb());
    }

    [Test]
    public void Render_ShouldShrinkCloud_WhenItDoesNotFitIntoImage_Test()
    {
        Tag[] tags = [CreateTag(-1000, 0, 200), CreateTag(1000, 0, 200)];

        using var image = new Bitmap(300, 200);
        renderer.Render(image, tags, FontFamilyName, CreateSettings(300, 200));

        var wordBounds = GetWordBounds(image);
        wordBounds.Left
            .Should()
            .BeGreaterThan(0);
        wordBounds.Right
            .Should()
            .BeLessThan(image.Width);
    }

    [Test]
    public void Render_ShouldShrinkCloud_WhenItIsHigherThanWideImage_Test()
    {
        Tag[] tags = [CreateTag(0, -1000, 200), CreateTag(0, 1000, 200)];

        using var image = new Bitmap(600, 200);
        renderer.Render(image, tags, FontFamilyName, CreateSettings(600, 200));

        var wordBounds = GetWordBounds(image);
        wordBounds.Top
            .Should()
            .BeGreaterThan(0);
        wordBounds.Bottom
            .Should()
            .BeLessThan(image.Height);
    }

    private static RenderSettings CreateSettings(int width, int height)
    {
        return new RenderSettings(new Size(width, height), backgroundColor, [wordColor], CyclicColorScheme.SchemeName);
    }

    private static Tag CreateTag(int x, int y, float fontSize)
    {
        var size = new GraphicsWordMeasurer().Measure("ЖЖЖ", FontFamilyName, fontSize);
        return new Tag("ЖЖЖ", 1, fontSize, new Rectangle(new Point(x - size.Width / 2, y - size.Height / 2), size));
    }

    private static IEnumerable<int> GetPixels(Bitmap image)
    {
        for (var x = 0; x < image.Width; x++)
        {
            for (var y = 0; y < image.Height; y++)
            {
                var pixel = image.GetPixel(x, y);
                yield return pixel.ToArgb();
            }
        }
    }

    private static Rectangle GetWordBounds(Bitmap image)
    {
        var wordPixels = new List<Point>();
        for (var x = 0; x < image.Width; x++)
        {
            for (var y = 0; y < image.Height; y++)
            {
                var pixel = image.GetPixel(x, y);
                if (pixel.ToArgb() != backgroundColor.ToArgb())
                    wordPixels.Add(new Point(x, y));
            }
        }

        return Rectangle.FromLTRB(
            wordPixels.Min(point => point.X),
            wordPixels.Min(point => point.Y),
            wordPixels.Max(point => point.X) + 1,
            wordPixels.Max(point => point.Y) + 1);
    }
}
