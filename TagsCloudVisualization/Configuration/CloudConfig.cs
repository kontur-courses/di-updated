namespace TagsCloudVisualization.Configuration;

/// <summary>
/// Настройки для построения облаков по одному тексту
/// </summary>
public sealed class CloudConfig
{
    /// <summary>
    /// Файл со словами, по одному в строке
    /// </summary>
    public required string InputFile { get; init; }

    /// <summary>
    /// Скучные слова, которые пропускаем при подсчёте
    /// </summary>
    public string[] BoringWords { get; init; } =
    [
        "и", "а", "но", "да", "или", "что", "как", "не", "ни", "же", "бы", "ли", "то",
        "в", "во", "на", "к", "ко", "с", "со", "по", "у", "о", "об", "из", "до", "от", "за", "для",
        "под", "над", "при", "без", "через", "я", "ты", "он", "она", "оно", "мы", "вы", "они", "это",
        "его", "её", "их", "мне", "меня", "мой", "твой", "наш", "ваш", "свой", "все", "всё", "был", "была"
    ];

    /// <summary>
    /// Варианты облака для одного и того же набора слов
    /// </summary>
    public required ImageConfig[] Images { get; init; }
}