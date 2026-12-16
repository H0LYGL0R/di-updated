using System.Drawing.Imaging;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Core.Saving;

public sealed class PngImageSaver : FormatImageSaver
{
    public PngImageSaver(BitmapCloudRenderer renderer)
        : base(renderer, ImageFormat.Png, ".png")
    {
    }
}
