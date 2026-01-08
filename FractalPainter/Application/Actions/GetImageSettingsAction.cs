using System.Net;
using System.Text.Json;
using FractalPainting.Infrastructure.Common;
using FractalPainting.Infrastructure.Injection;
using FractalPainting.Infrastructure.UiActions;

namespace FractalPainting.Application.Actions;

public class GetImageSettingsAction : IApiAction, INeed<IImageSettingsProvider>
{
    private IImageSettingsProvider? imageSettingsProvider;

    public string Endpoint => "/settings";

    public string HttpMethod => "GET";

    public int Perform(Stream inputStream, Stream outputStream)
    {
        var settings = imageSettingsProvider?.ImageSettings;
        JsonSerializer.Serialize(outputStream, settings);
        return (int)HttpStatusCode.OK;
    }

    public void SetDependency(IImageSettingsProvider dependency)
    {
        imageSettingsProvider = dependency;
    }
}