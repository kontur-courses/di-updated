using System.Drawing;

namespace TagsCloud.Core.Rendering;

public static class ColorParser
{
    public static Color Parse(string value, string paramName)
    {
        try
        {
            var color = ColorTranslator.FromHtml(value.Trim());
            if (color.IsEmpty)
                throw new ArgumentException($"Invalid color '{value}'.", paramName);

            return color;
        }
        catch (Exception ex) when (ex is not ArgumentException)
        {
            throw new ArgumentException($"Invalid color '{value}'.", paramName, ex);
        }
    }
}
