namespace TagsCloud.Text.WordProcessing;

public static class FrequencyCounter
{
    public static Dictionary<string, int> CountFrequencies(IEnumerable<string> words)
    {
        var frequencyDict = new Dictionary<string, int>();

        foreach (var word in words)
        {
            if (frequencyDict.TryGetValue(word, out var value))
                frequencyDict[word] = ++value;
            else
                frequencyDict[word] = 1;
        }

        return frequencyDict;
    }
}