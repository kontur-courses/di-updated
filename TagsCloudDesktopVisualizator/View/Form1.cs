using System.Drawing.Imaging;
using TagsCloudContainer;
using TagsCloudDesktopVisualizator.View.Abstractions;

namespace TagsCloudDesktopVisualizator.View;

public sealed class Form1 : Form, ITagCloudView
{
    private readonly TextBox _inputFileTextBox = new();
    private readonly Button _browseInputButton = new();
    private readonly ComboBox _fontComboBox = new();
    private readonly NumericUpDown _widthNumericUpDown = new();
    private readonly NumericUpDown _heightNumericUpDown = new();
    private readonly NumericUpDown _minFontSizeNumericUpDown = new();
    private readonly NumericUpDown _maxFontSizeNumericUpDown = new();
    private readonly NumericUpDown _spiralStepNumericUpDown = new();
    private readonly NumericUpDown _radiusOffsetNumericUpDown = new();
    private readonly NumericUpDown _indentNumericUpDown = new();
    private readonly Button _textColorButton = new();
    private readonly Button _backgroundColorButton = new();
    private readonly Button _generateButton = new();
    private readonly Button _saveButton = new();
    private readonly ProgressBar _progressBar = new();
    private readonly Label _statusLabel = new();
    private readonly PictureBox _previewPictureBox = new();
    private Color _textColor = Color.Black;
    private Color _backgroundColor = Color.White;

    public event EventHandler? InputFileRequested;
    public event EventHandler? GenerateRequested;
    public event EventHandler? SaveRequested;
    public event EventHandler? TextColorRequested;
    public event EventHandler? BackgroundColorRequested;

    public string FontFamily => _fontComboBox.Text;
    public int ImageWidth => (int)_widthNumericUpDown.Value;
    public int ImageHeight => (int)_heightNumericUpDown.Value;
    public Color TextColor => _textColor;
    public Color BackgroundColor => _backgroundColor;
    public int MinFontSize => (int)_minFontSizeNumericUpDown.Value;
    public int MaxFontSize => (int)_maxFontSizeNumericUpDown.Value;
    public double SpiralStep => (double)_spiralStepNumericUpDown.Value;
    public double RadiusOffset => (double)_radiusOffsetNumericUpDown.Value;
    public int Indent => (int)_indentNumericUpDown.Value;
    public string InputPath
    {
        get => _inputFileTextBox.Text;
        set => _inputFileTextBox.Text = value.Trim();
    }

    public Form1()
    {
        Initialize();
    }

    private void Initialize()
    {
        Text = "Генератор облака тегов";
        ClientSize = new Size(1280, 720);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var inputLabel = CreateLabel("Входной файл:", 20, 30);
        ConfigureTextBox(_inputFileTextBox, inputLabel.Left + inputLabel.PreferredWidth + 10, inputLabel.Top, 450);
        ConfigureButton(_browseInputButton, "Обзор...", _inputFileTextBox.Right + 10, inputLabel.Top,
            (_, args) => InputFileRequested?.Invoke(this, args));

        var fontLabel = CreateLabel("Шрифт:", inputLabel.Left, inputLabel.Bottom + 20);
        _fontComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _fontComboBox.Location = new Point(fontLabel.Left + fontLabel.PreferredWidth + 10, fontLabel.Top);
        _fontComboBox.Size = new Size(180, 23);
        _fontComboBox.Items.AddRange(["Arial", "Calibri", "Consolas", "Segoe UI", "Times New Roman"]);
        _fontComboBox.SelectedIndex = 0;
        var widthLabel = CreateLabel("Ширина:", _fontComboBox.Right + 10, fontLabel.Top);
        ConfigureNumeric(_widthNumericUpDown, widthLabel.Left + widthLabel.PreferredWidth + 10, fontLabel.Top, 50, 5000, 1000, 0, 10);
        var heightLabel = CreateLabel("Высота:", _widthNumericUpDown.Right + 10, fontLabel.Top);
        ConfigureNumeric(_heightNumericUpDown, heightLabel.Left + heightLabel.PreferredWidth + 10, fontLabel.Top, 50, 5000, 1000, 0, 10);

        var textColorLabel = CreateLabel("Цвет текста:", fontLabel.Left, fontLabel.Bottom + 20);
        ConfigureColorButton(_textColorButton, textColorLabel.Left + textColorLabel.PreferredWidth + 10,
            textColorLabel.Top, _textColor,
            (_, args) => TextColorRequested?.Invoke(this, args));
        var backgroundColorLabel = CreateLabel("Цвет фона:", _textColorButton.Right + 10, textColorLabel.Top);
        ConfigureColorButton(_backgroundColorButton, backgroundColorLabel.Left + backgroundColorLabel.PreferredWidth + 10,
            textColorLabel.Top, _backgroundColor,
            (_, args) => BackgroundColorRequested?.Invoke(this, args));

        var minFontSizeLabel = CreateLabel("MinFontSize:", textColorLabel.Left, textColorLabel.Bottom + 20);
        ConfigureNumeric(_minFontSizeNumericUpDown, minFontSizeLabel.Left + minFontSizeLabel.PreferredWidth + 10, minFontSizeLabel.Top, 1, 100, 8, 0, 1);
        var maxFontSizeLabel = CreateLabel("MaxFontSize:", _minFontSizeNumericUpDown.Right + 10, minFontSizeLabel.Top);
        ConfigureNumeric(_maxFontSizeNumericUpDown, maxFontSizeLabel.Left + maxFontSizeLabel.PreferredWidth + 10, minFontSizeLabel.Top, 1, 100, 60, 0, 1);

        var spiralStepLabel = CreateLabel("SpiralStep:", minFontSizeLabel.Left, minFontSizeLabel.Bottom + 20);
        ConfigureNumeric(_spiralStepNumericUpDown, spiralStepLabel.Left + spiralStepLabel.PreferredWidth + 10, spiralStepLabel.Top, 0.01m, 10, 0.5m, 2, 0.05m);
        var radiusOffsetLabel = CreateLabel("RadiusOffset:", _spiralStepNumericUpDown.Right + 10, spiralStepLabel.Top);
        ConfigureNumeric(_radiusOffsetNumericUpDown, radiusOffsetLabel.Left + radiusOffsetLabel.PreferredWidth + 10, spiralStepLabel.Top, 0.5m, 50m, 3m, 1, 0.1m);
        var indentLabel = CreateLabel("Indent:", _radiusOffsetNumericUpDown.Right + 10, spiralStepLabel.Top);
        ConfigureNumeric(_indentNumericUpDown, indentLabel.Left + indentLabel.PreferredWidth + 10, spiralStepLabel.Top, 0, 100, 5, 0, 1);

        ConfigureButton(_generateButton, "Создать облако", spiralStepLabel.Left, spiralStepLabel.Bottom + 20,
            (_, args) => GenerateRequested?.Invoke(this, args));
        ConfigureButton(_saveButton, "Сохранить как", _generateButton.Left + _generateButton.PreferredSize.Width + 10, _generateButton.Top,
            (_, args) => SaveRequested?.Invoke(this, args));
        _saveButton.Enabled = false;

        _statusLabel.AutoSize = true;
        _statusLabel.Location = new Point(_generateButton.Left, _generateButton.Bottom + 20);
        _statusLabel.Text = "Выберите файл для обработки.";

        _progressBar.Location = new Point(_statusLabel.Left, _statusLabel.Bottom + 20);
        _progressBar.Size = new Size(_browseInputButton.Left + _browseInputButton.PreferredSize.Width, 20);
        _progressBar.Visible = false;
        _progressBar.Style = ProgressBarStyle.Marquee;

        var previewLabel = CreateLabel("Предпросмотр:", _browseInputButton.Left + _browseInputButton.PreferredSize.Width + 20, inputLabel.Top);
        _previewPictureBox.Location = new Point(_browseInputButton.Left + _browseInputButton.PreferredSize.Width + 20, previewLabel.Bottom + 10);
        _previewPictureBox.Size = new Size(550, 550);
        _previewPictureBox.BorderStyle = BorderStyle.FixedSingle;
        _previewPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        _previewPictureBox.BackColor = Color.White;

        Controls.AddRange([inputLabel, _inputFileTextBox, _browseInputButton,
            fontLabel, _fontComboBox, widthLabel, _widthNumericUpDown,
            heightLabel, _heightNumericUpDown, textColorLabel, _textColorButton, backgroundColorLabel,
            _backgroundColorButton, minFontSizeLabel, _minFontSizeNumericUpDown, maxFontSizeLabel,
            _maxFontSizeNumericUpDown, spiralStepLabel, _spiralStepNumericUpDown, radiusOffsetLabel,
            _radiusOffsetNumericUpDown, indentLabel, _indentNumericUpDown, _generateButton, _saveButton,
            _statusLabel, _progressBar,
            previewLabel, _previewPictureBox]);
    }

    public Color? SelectColor(Color currentColor)
    {
        using var dialog = new ColorDialog { Color = currentColor, FullOpen = true };
        return dialog.ShowDialog() == DialogResult.OK ? dialog.Color : null;
    }

    public void SetTextColor(Color color)
    {
        _textColor = color;
        _textColorButton.BackColor = color;
    }

    public void SetBackgroundColor(Color color)
    {
        _backgroundColor = color;
        _backgroundColorButton.BackColor = color;
    }

    public string? SelectInputFile()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Текстовые файлы (*.txt;*.doc;*.docx)|*.txt;*.doc;*.docx|Все файлы (*.*)|*.*",
            Title = "Выберите файл со словами для обработки",
        };
        return dialog.ShowDialog() == DialogResult.OK ? dialog.FileName : null;
    }

    public (string?, ImageFormat?) SelectOutputFile()
    {
        var supportedOutputFormats = ImageFormatParser.GetSupportedFormatsArray();
        using var dialog = new SaveFileDialog
        {
            Filter = string.Join("|", supportedOutputFormats.Select(format => $"{format.ToUpper()} изображение (*.{format})|*.{format}")),
            DefaultExt = "png",
            AddExtension = true,
            Title = "Выберите файл для сохранения",
            FileName = "tag-cloud.png",
            FilterIndex = Math.Max(1, Array.IndexOf(supportedOutputFormats, "png") + 1),
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return (null, null);

        var extension = Path.GetExtension(dialog.FileName)
            .TrimStart('.')
            .ToLowerInvariant();

        if (!ImageFormatParser.TryParse(extension, out var outputFormat))
            return (null, null);

        return (dialog.FileName, outputFormat);
    }

    public void SetProcessing(bool processing, string status)
    {
        _generateButton.Enabled = !processing;
        _browseInputButton.Enabled = !processing;
        _saveButton.Enabled = !processing && _previewPictureBox.Image is not null;
        _progressBar.Visible = processing;
        _statusLabel.Text = status;
    }

    public void SetSaveEnabled(bool enabled)
    {
        _saveButton.Enabled = enabled;
    }

    public void ShowPreview(Bitmap? image)
    {
        _previewPictureBox.Image = image;
    }

    public void ShowError(string message)
    {
        MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private static void ConfigureColorButton(Button button, int x, int y, Color color,
        EventHandler handler)
    {
        button.Location = new Point(x, y);
        button.AutoSize = true;
        button.BackColor = color;
        button.UseVisualStyleBackColor = false;
        button.Click += handler;
    }

    private static Label CreateLabel(string text, int x, int y) =>
        new() { AutoSize = true, Location = new Point(x, y), Text = text };

    private static void ConfigureTextBox(TextBox textBox, int x, int y, int width)
    {
        textBox.Location = new Point(x, y);
        textBox.Size = new Size(width, 20);
    }

    private static void ConfigureButton(Button button, string text, int x, int y, EventHandler? handler)
    {
        button.Location = new Point(x, y);
        button.AutoSize = true;
        button.Text = text;
        button.Click += handler;
    }

    private static void ConfigureNumeric(NumericUpDown control, int x, int y,
        decimal minimum, decimal maximum, decimal value,
        int decimalPlaces, decimal increment)
    {
        control.Location = new Point(x, y);
        control.AutoSize = true;
        control.Minimum = minimum;
        control.Maximum = maximum;
        control.DecimalPlaces = decimalPlaces;
        control.Increment = increment;
        control.Value = value;
    }
}
