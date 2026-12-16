using TagsCloudContainer.Models;
using TagsCloudDesktopVisualizator.Model.Abstractions;
using TagsCloudDesktopVisualizator.View.Abstractions;

namespace TagsCloudDesktopVisualizator.Controller;


public sealed class TagCloudController
{
    private readonly ITagCloudModel _model;
    private ITagCloudView _view;
    private Bitmap? _preview;

    public TagCloudController(ITagCloudModel model, ITagCloudView view)
    {
        _model = model;
        _view = view;
        view.InputFileRequested += OnInputFileRequested;
        view.GenerateRequested += OnGenerateRequested;
        view.SaveRequested += OnSaveRequested;
        view.TextColorRequested += OnTextColorRequested;
        view.BackgroundColorRequested += OnBackgroundColorRequested;
    }

    private void OnInputFileRequested(object? sender, EventArgs e)
    {
        var path = _view.SelectInputFile();
        if (path is not null)
            _view.InputPath = path;
    }

    private void OnTextColorRequested(object? sender, EventArgs e)
    {
        var color = _view.SelectColor(_view.TextColor);
        if (color.HasValue)
            _view.SetTextColor(color.Value);
    }

    private void OnBackgroundColorRequested(object? sender, EventArgs e)
    {
        var color = _view.SelectColor(_view.BackgroundColor);
        if (color.HasValue)
            _view.SetBackgroundColor(color.Value);
    }

    private async void OnGenerateRequested(object? sender, EventArgs e)
    {
        var inputPath = _view.InputPath;
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            _view.ShowError("Выберите файл для обработки.");
            return;
        }

        if (!File.Exists(inputPath))
        {
            _view.ShowError("Выбранный файл не существует.");
            return;
        }

        if (_view.MinFontSize <= 0 || _view.MaxFontSize  <= 0 || _view.MinFontSize > _view.MaxFontSize)
        {
            _view.ShowError("Некоректный размер шрифтов");
            return;
        }

        try
        {
            var settings = CreateTagCloudSettings();
            _view.SetProcessing(true, "Обработка файла...");

            var preview = await Task.Run(() => _model.GenerateTagCloud(settings, inputPath));
            _preview?.Dispose();
            _preview = preview;
            _view.ShowPreview(_preview);
            _view.SetSaveEnabled(true);
            _view.SetProcessing(false, "Предпросмотр готов. Проверьте изображение и нажмите «Сохранить как».");
        }
        catch (Exception exception)
        {
            _view.SetProcessing(false, "Ошибка обработки.");
            _view.ShowError(exception.Message);
        }
    }

    private void OnSaveRequested(object? sender, EventArgs e)
    {
        if (_preview is null)
            return;

        var (path, imageFormat) = _view.SelectOutputFile();
        if (path is null || imageFormat is null)
            return;

        try
        {
            var directory = Path.GetDirectoryName(Path.GetFullPath(path));
            if (string.IsNullOrWhiteSpace(directory))
                throw new InvalidOperationException("Не удалось определить каталог выходного файла.");

            Directory.CreateDirectory(directory);
            _preview.Save(path, imageFormat);
            _view.SetProcessing(false, $"Файл сохранён: {path}");
        }
        catch (Exception exception)
        {
            _view.ShowError(exception.Message);
        }
    }

    private TagCloudSettings CreateTagCloudSettings()
    {
        return new TagCloudSettings()
        {
            FontFamily = _view.FontFamily,
            MinFontSize = _view.MinFontSize,
            MaxFontSize = _view.MaxFontSize,
            ImageWidth = _view.ImageWidth,
            ImageHeight = _view.ImageHeight,
            BackgroundColor = _view.BackgroundColor,
            TextColor = _view.TextColor,
            SpiralStep = _view.SpiralStep,
            RadiusOffset = _view.RadiusOffset,
            Indent = _view.Indent
        };
    }
}
