using TagsCloudDesktopVisualizator.Controller;
using TagsCloudDesktopVisualizator.View.Abstractions;

namespace TagsCloudDesktopVisualizator;

public sealed class TagCloudApplication
{
    private readonly Form _mainForm;
    private readonly TagCloudController _controller;

    public TagCloudApplication(ITagCloudView view, TagCloudController controller)
    {
        _mainForm = view as Form
            ?? throw new InvalidOperationException("Представление должно быть WinForms-формой.");
        _controller = controller;
    }

    public void Run()
    {
        Application.Run(_mainForm);
    }
}
