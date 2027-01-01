using System.Drawing;
using TagsCloud.Core.Common;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;

namespace TagsCloud.Core.Rendering.Colorers;

internal static class ColoringHelpers
{
    public static Color GetSecondaryColor(CloudGenerationSettings settings, string parameterName)
    {
        var raw = settings.ColoringParameters.GetParameter(parameterName);
        return raw is null
            ? Interpolate(settings.BackgroundColor, settings.ForegroundColor, 0.35)
            : ColorParser.Parse(raw, nameof(settings));
    }

    public static Color Interpolate(Color from, Color to, double ratio)
    {
        var t = Math.Clamp(ratio, 0.0, 1.0);
        return Color.FromArgb(
            LerpChannel(from.A, to.A, t),
            LerpChannel(from.R, to.R, t),
            LerpChannel(from.G, to.G, t),
            LerpChannel(from.B, to.B, t));
    }

    private static int LerpChannel(byte from, byte to, double t) =>
        (int)Math.Round(from + (to - from) * t);
}
