using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WordCloudGenerator.Words
{
    public class Word
    {
        public string Text { get; }
        public int Frequency { get; }

        public Word(string text, int frequency)
        {
            Text = text;
            Frequency = frequency;
        }
    }
}
