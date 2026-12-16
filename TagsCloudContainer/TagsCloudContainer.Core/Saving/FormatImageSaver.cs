using System.Drawing.Imaging;
using System.Drawing;
using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Saving;

public abstract class FormatImageSaver : IImageSaver
{
    private readonly BitmapCloudRenderer renderer;
    private readonly ImageFormat format;
    private readonly IReadOnlyList<string> extensions;

    protected FormatImageSaver(BitmapCloudRenderer renderer, ImageFormat format, params string[] extensions)
    {
        this.renderer = renderer;
        this.format = format;
        this.extensions = extensions;
    }

    public bool CanSave(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var extension = Path.GetExtension(filePath);
        return extensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
    }

    public void Save(IReadOnlyList<Tag> tags, FontSettings font, RenderSettings settings, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath))!;
        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException($"Directory '{directory}' not found");

        using var image = new Bitmap(settings.ImageSize.Width, settings.ImageSize.Height);
        renderer.Render(image, tags, font.FamilyName, settings);
        image.Save(filePath, format);
    }
}
