using TagsCloudContainer.FileService.Abstractions;
using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudSavingService.Abstractions;
using TagsCloudContainer.TagCloudService.Abstractions;
using TagsCloudDesktopVisualizator.Model.Abstractions;

namespace TagsCloudDesktopVisualizator.Model;

public class TagCloudModel : ITagCloudModel
{
    private readonly IFileService _fileService;
    private readonly ITagCloudService _tagCloudService;
    private readonly ITagCloudSavingService _tagCloudSavingService;

    public TagCloudModel(IFileService fileService, ITagCloudService tagCloudService, ITagCloudSavingService tagCloudSavingService)
    {
        _fileService = fileService;
        _tagCloudService = tagCloudService;
        _tagCloudSavingService = tagCloudSavingService;
    }

    public Bitmap GenerateTagCloud(TagCloudSettings settings, string inputPath)
    {
        var words = _fileService.GetFileWords(inputPath);
        var rectangledWords = _tagCloudService.GetTagCloudWordRectangles(words, settings);

        var tagCloud = _tagCloudSavingService.Render(rectangledWords, new TagCloudSaverSettings
        {
            FontFamily = settings.FontFamily,
            OutputFileName = settings.OutputFileName,
            ImageFormat = settings.ImageFormat,
            ImageWidth = settings.ImageWidth,
            ImageHeight = settings.ImageHeight,
            TextColor = settings.TextColor,
            BackgroundColor = settings.BackgroundColor,
        });
        return tagCloud;
    }
}
