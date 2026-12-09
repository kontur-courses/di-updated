using System.Drawing;

public interface IColoringStrategy
{
    Color GetColor(string word, int frequency, int maxFrequency);
}
