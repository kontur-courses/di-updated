using System.Drawing;

namespace TagsCloudContainer.Core.Saving;

public interface IImageSaver
{
    bool CanSave(string filePath);

    void Save(Image image, string filePath);
}
