using TagsCloudContainer.Core.Rendering;
using TagsCloudContainer.Core.Tags;

namespace TagsCloudContainer.Core.Saving;

public interface IImageSaver
{
    bool CanSave(string filePath);

    void Save(IReadOnlyList<Tag> tags, FontSettings font, RenderSettings settings, string filePath);
}
