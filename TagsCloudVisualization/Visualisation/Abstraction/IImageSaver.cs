using System.Drawing;

public interface IImageSaver
{
    void Save(Image image, string filePath);
}
