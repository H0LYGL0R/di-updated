using System.Drawing.Imaging;
using TagsCloudContainer.Core.Rendering;

namespace TagsCloudContainer.Core.Saving;

public sealed class JpegImageSaver : FormatImageSaver
{
    public JpegImageSaver(BitmapCloudRenderer renderer)
        : base(renderer, ImageFormat.Jpeg, ".jpg", ".jpeg")
    {
    }
}
