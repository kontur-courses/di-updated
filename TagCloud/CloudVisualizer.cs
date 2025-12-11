using System.Drawing;
using System.Drawing.Imaging;

namespace TagCloud;

public class CloudVisualizer : ICloudVisualizer
{
    public void DrawTagCloud(IEnumerable<Tag> rectangles, string filename, PictureSettings pictureSettings)
    {
        
    }
    
    public void DrawRectangles(IEnumerable<Rectangle> rectangles, string filename, PictureSettings pictureSettings)
    {
        var bitmap = new Bitmap(pictureSettings.Width, pictureSettings.Height);
        var graphics = Graphics.FromImage(bitmap);

        foreach (var rect in rectangles)
        {
            graphics.FillRectangle(Brushes.LightBlue, rect);
            graphics.DrawRectangle(Pens.Black, rect);
        }
        
        var projectRoot = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
        var imagesPath = Path.Combine(projectRoot, "Images");
        Directory.CreateDirectory(imagesPath);
        bitmap.Save(Path.Combine(
            imagesPath, filename+'.'+pictureSettings.ImageFormat.ToString().ToLower()
            ), pictureSettings.ImageFormat);
    }
}

public record Tag
{
    Rectangle Rectangle { get; init; }
    string Text { get; init; }
}