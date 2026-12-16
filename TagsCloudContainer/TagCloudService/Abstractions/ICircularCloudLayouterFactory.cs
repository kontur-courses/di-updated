using TagsCloudContainer.Models;

namespace TagsCloudContainer.TagCloudService.Abstractions;

public interface ICircularCloudLayouterFactory
{
    ICircularCloudLayouter CreateNewLayouter(CircularCloudLayouterSettings circularCloudLayouterSettings);
}
