using System.Drawing.Imaging;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Core.Saving;

public sealed class BmpImageSaver : FormatImageSaver
{
    public BmpImageSaver(BitmapCloudRenderer renderer)
        : base(renderer, ImageFormat.Bmp, ".bmp")
    {
    }
}
