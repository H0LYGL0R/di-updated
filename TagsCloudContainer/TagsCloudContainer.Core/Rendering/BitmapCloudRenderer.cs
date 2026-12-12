using System.Drawing;
using System.Drawing.Text;
using TagsCloudContainer.Core.Layout;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Rendering;

public sealed class BitmapCloudRenderer : ICloudRenderer
{
    private const int ImageMargin = 10;

    private readonly ColorSchemeSelector colorSchemeSelector;

    public BitmapCloudRenderer(ColorSchemeSelector colorSchemeSelector)
    {
        this.colorSchemeSelector = colorSchemeSelector;
    }

    public Bitmap Render(IReadOnlyList<Tag> tags, string fontFamilyName, RenderSettings settings)
    {
        ArgumentNullException.ThrowIfNull(tags);
        ArgumentException.ThrowIfNullOrWhiteSpace(fontFamilyName);
        ArgumentNullException.ThrowIfNull(settings);

        var image = new Bitmap(settings.ImageSize.Width, settings.ImageSize.Height);
        using var graphics = Graphics.FromImage(image);
        ClearCanvas(graphics, settings);

        if (tags.Count == 0)
            return image;

        using var fontFamily = new FontFamily(fontFamilyName);
        var colors = PickColors(tags, settings);
        FitCloudIntoImage(graphics, tags, settings.ImageSize);
        DrawTags(graphics, tags, fontFamily, colors);

        return image;
    }

    private static void ClearCanvas(Graphics graphics, RenderSettings settings)
    {
        graphics.Clear(settings.BackgroundColor);
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
    }

    private IReadOnlyList<Color> PickColors(IReadOnlyList<Tag> tags, RenderSettings settings)
    {
        return colorSchemeSelector
            .Select(settings.ColorSchemeName)
            .PickColors(tags, settings.Palette);
    }

    private static void DrawTags(Graphics graphics, IReadOnlyList<Tag> tags, FontFamily fontFamily,
        IReadOnlyList<Color> colors)
    {
        for (var i = 0; i < tags.Count; i++)
            DrawTag(graphics, tags[i], fontFamily, colors[i]);
    }

    private static void FitCloudIntoImage(Graphics graphics, IReadOnlyList<Tag> tags, Size imageSize)
    {
        var cloudBounds = tags
            .Select(tag => tag.Bounds)
            .ToList()
            .GetBoundingBox();
        var availableWidth = Math.Max(1, imageSize.Width - 2 * ImageMargin);
        var availableHeight = Math.Max(1, imageSize.Height - 2 * ImageMargin);
        var scale = Math.Min(1f, Math.Min(
            (float)availableWidth / cloudBounds.Width,
            (float)availableHeight / cloudBounds.Height));
        var cloudCenter = cloudBounds.GetCenter();

        graphics.TranslateTransform(imageSize.Width / 2f, imageSize.Height / 2f);
        graphics.ScaleTransform(scale, scale);
        graphics.TranslateTransform(-cloudCenter.X, -cloudCenter.Y);
    }

    private static void DrawTag(Graphics graphics, Tag tag, FontFamily fontFamily, Color color)
    {
        using var font = new Font(fontFamily, tag.FontSize, GraphicsUnit.Pixel);
        using var brush = new SolidBrush(color);
        graphics.DrawString(tag.Word, font, brush, tag.Bounds.Location, StringFormat.GenericTypographic);
    }
}
