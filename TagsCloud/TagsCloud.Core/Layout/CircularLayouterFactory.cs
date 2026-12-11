using System.Drawing;
using TagsCloud.Core.Common;
using TagsCloud.Core.Models;

namespace TagsCloud.Core.Layout;

public class CircularLayouterFactory : ILayouterFactory
{
    public const string RadiusStepParameter = "radius-step";
    public const string AngleStepParameter = "angle-step";
    public const string CenterXParameter = "center-x";
    public const string CenterYParameter = "center-y";

    public string AlgorithmName => "circular";

    public ICloudLayouter Create(CloudGenerationSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var parameters = settings.AlgorithmParameters;
        var radiusStep = parameters.GetParameter(RadiusStepParameter, 0.5f);
        var angleStep = parameters.GetParameter(AngleStepParameter, 0.05);
        var center = new Point(
            parameters.GetParameter(CenterXParameter, 0),
            parameters.GetParameter(CenterYParameter, 0));

        return new CircularCloudLayouter(center, radiusStep, angleStep);
    }
}
