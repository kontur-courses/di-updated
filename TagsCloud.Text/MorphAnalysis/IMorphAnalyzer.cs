namespace TagsCloud.Text.MorphAnalysis;

public interface IMorphAnalyzer
{
    WordInfo Analyze(string word);
}

public record WordInfo(string Lemma, WordClass Class);

public enum WordClass
{
    Adjective,   // Прилагательное
    Adverb,      // Наречие
    Conjunction, // Союз
    Noun,        // Существительное
    Preposition, // Предлог
    Pronoun,     // Местоимение
    Proper,    // Собственное имя
    Verb,        // Глагол
    Undefined    // Другое
}