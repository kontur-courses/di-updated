using TagsCloudDesktopVisualizator.Abstractions;

namespace TagsCloudDesktopVisualizator;

public sealed class WinFormsApplication
{
    private readonly Form _mainForm;
    private readonly ICloudGeneratorController _controller;

    public WinFormsApplication(ICloudGeneratorView view, ICloudGeneratorController controller)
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
