using System.Drawing;
using TagsCloudVisualization;

public static class Program
{
    public static void Main(string[] args)
    {
        var input = args[0];
        var output = args[1];
        var width = int.Parse(args[2]);
        var height = int.Parse(args[3]);
        var font = args[4];
        var textColor = Color.FromName(args[5]);
        var backgroundColor = Color.FromName(args[6]);
        var generatorName = "spiral";
        if(args.Length > 7)
            generatorName = args[7];
        var blacklistFile = args.Length > 8 ? args[8] : null;

        var runner = new Composition().Root;

        var options = new TagCloudOptions
        {
            InputFile = input,
            OutputFile = output,
            ImageWidth = width,
            ImageHeight = height,
            FontName = font,
            TextColor = textColor.IsKnownColor ? textColor : Color.Black,
            BackgroundColor = backgroundColor.IsKnownColor ? backgroundColor : Color.White,
            PointGenerator = generatorName,
            BlacklistFile = blacklistFile,
        };

        runner.Run(options);
    }
}