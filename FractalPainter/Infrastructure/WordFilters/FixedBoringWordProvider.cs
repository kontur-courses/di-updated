using FractalPainting.Abstractions;

namespace FractalPainting.Infrastructure;

public class FixedBoringWordProvider : IWordFilter
{
    private static readonly Dictionary<PartOfSpeech, string[]> WordsByPartOfSpeech = new()
    {
        [PartOfSpeech.Preposition] =
        [
            "в", "на", "за", "под", "над", "из", "у", "к", "с", "от",
            "до", "по", "при", "для", "без", "через", "между", "около",
            "перед", "после", "вокруг", "об", "о"
        ],
        [PartOfSpeech.Conjunction] =
        [
            "и", "а", "но", "или", "либо", "да", "если", "что",
            "чтобы", "потому", "ибо", "хотя", "когда", "пока"
        ],
        [PartOfSpeech.Pronoun] =
        [
            "я", "ты", "он", "она", "оно", "мы", "вы", "они",
            "меня", "тебя", "его", "ее", "её", "нас", "вас", "их",
            "мне", "тебе", "ему", "ей", "нам", "вам", "им",
            "мой", "твой", "свой", "наш", "ваш",
            "это", "этот", "тот", "такой", "каждый", "любой", "весь",
            "сам", "самый", "кто", "какой", "чей", "который",
            "никто", "ничто", "некто", "нечто"
        ],
        [PartOfSpeech.Particle] =
        [
            "не", "ни", "бы", "ли", "же", "ведь", "даже",
            "только", "лишь", "именно", "разве", "неужели", "вот"
        ],
        [PartOfSpeech.Verb] =
        [
            "быть", "есть", "был", "была", "было", "были", "будет", "будут"
        ],
        [PartOfSpeech.Adverb] =
        [
            "там", "тут", "здесь", "уже", "еще", "ещё", "очень", "так"
        ]
    };

    private readonly HashSet<string> boringWords;

    public FixedBoringWordProvider() : this(WordsByPartOfSpeech.Keys)
    {
    }

    /// <summary>
    /// Исключает только слова из выбранных встроенных групп
    /// </summary>
    public FixedBoringWordProvider(IEnumerable<PartOfSpeech> excludedGroups)
    {
        var groups = new HashSet<PartOfSpeech>(
            excludedGroups ?? []);

        if (groups.Count == 0)
            groups.UnionWith(WordsByPartOfSpeech.Keys);

        boringWords = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var group in groups)
        {
            if (WordsByPartOfSpeech.TryGetValue(group, out var words))
                boringWords.UnionWith(words);
        }
    }

    public bool IsAllowed(string word)
    {
        return !boringWords.Contains(word.Trim());
    }
}
