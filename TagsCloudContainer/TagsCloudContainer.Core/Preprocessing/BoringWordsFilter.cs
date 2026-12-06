namespace TagsCloudContainer.Core.Preprocessing;

public sealed class BoringWordsFilter : IWordFilter
{
    private static readonly HashSet<string> boringWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "а", "без", "бы", "был", "была", "были", "было", "быть", "в", "вам", "вас", "весь", "во", "вот", "все",
        "всё", "всего", "всех", "вы", "где", "да", "даже", "для", "до", "его", "ее", "её", "если", "есть",
        "еще", "ещё", "же", "за", "здесь", "и", "из", "или", "им", "их", "к", "как", "когда", "кто", "ли",
        "либо", "мне", "мной", "мы", "на", "над", "нам", "нас", "не", "него", "нее", "неё", "нет", "ни", "них",
        "но", "ну", "о", "об", "обо", "он", "она", "они", "оно", "от", "по", "под", "при", "про", "с", "со",
        "так", "также", "там", "тебе", "тебя", "то", "тоже", "только", "том", "ты", "у", "уж", "уже", "хотя",
        "чего", "чей", "чем", "что", "чтобы", "эта", "эти", "это", "этот", "я",
        "a", "about", "after", "all", "also", "an", "and", "any", "are", "as", "at", "be", "been", "but", "by",
        "can", "do", "for", "from", "had", "has", "have", "he", "her", "him", "his", "i", "if", "in", "into",
        "is", "it", "its", "me", "my", "no", "not", "of", "on", "or", "our", "she", "so", "than", "that", "the",
        "their", "them", "then", "there", "they", "this", "to", "up", "us", "was", "we", "were", "what", "when",
        "which", "who", "will", "with", "you", "your"
    };

    public bool IsAllowed(string word, PreprocessingSettings settings)
    {
        return !boringWords.Contains(word);
    }
}
