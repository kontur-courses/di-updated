using TagsCloudContainer.FileService.Abstractions;
using TagsCloudContainer.Models;
using TagsCloudContainer.TagCloudSavingService.Abstractions;
using TagsCloudContainer.TagCloudService.Abstractions;

namespace TagsCloudConsoleVisualizator;

public class App
{
    private readonly IFileService _fileService;
    private readonly ITagCloudService _tagCloudService;
    private readonly ITagCloudSavingService _tagCloudSavingService;

    public App(IFileService fileService, ITagCloudService tagCloudService, ITagCloudSavingService tagCloudSavingService)
    {
        _fileService = fileService;
        _tagCloudService = tagCloudService;
        _tagCloudSavingService = tagCloudSavingService;
    }

    public void Run(string input, string output, TagCloudSettings settings)
    {
        var words = _fileService.GetFileWords(input);
        var rectangledWords = _tagCloudService.GetTagCloudWordRectangles(words, settings);
        _tagCloudSavingService.Save(rectangledWords, new TagCloudSaverSettings
        {
            FontFamily = settings.FontFamily,
            OutputFileName = settings.OutputFileName,
            ImageFormat = settings.ImageFormat,
            ImageWidth = settings.ImageWidth,
            ImageHeight = settings.ImageHeight,
            TextColor = settings.TextColor,
            BackgroundColor = settings.BackgroundColor,
            OutputFilePath = output
        });
    }
}
