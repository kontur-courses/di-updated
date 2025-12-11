namespace TagCloud;

public class TagCloudBuilder(
    ICircularCloudLayouter circularCloudLayouter, 
    ICloudVisualizer cloudVisualizer, 
    ITextFilter parser,
    IFileReader fileReader) : ITagCloudBulder
{
    public PictureSettings Settings { get; set; }
    public string FilePath { get; set; }
    
    
    public void BuildCloud()
    {
        throw new NotImplementedException();
    }
}