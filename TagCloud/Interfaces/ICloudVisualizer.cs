namespace TagCloud;

public interface ICloudVisualizer
{
    public void DrawTagCloud(IEnumerable<Tag> tags, string filename, PictureSettings pictureSettings);
}