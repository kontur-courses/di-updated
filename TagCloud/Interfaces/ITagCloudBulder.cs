namespace TagCloud;

public interface ITagCloudBulder
{
    public PictureSettings Settings { get; set; }
    public void BuildCloud();
}