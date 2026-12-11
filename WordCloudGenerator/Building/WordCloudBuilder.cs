using System;
using System.Collections.Generic;
using WordCloudGenerator.Building.Interfaces;
using WordCloudGenerator.Layout.Interfaces;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGenerator.Building
{
    internal class WordCloudBuilder : IWordCloudBuilder
    {
        private readonly IWordSourceResolver sourceResolver;
        private readonly IWordProcessor processor;
        private readonly IWordFilter filter;
        private readonly IWordFrequencyCounter frequencyCounter;
        private readonly IWordSizeCalculator sizeCalculator;
        private readonly ILayouterFactory layouterFactory;

        public WordCloudBuilder(
            IWordSourceResolver sourceResolver,
            IWordProcessor processor,
            IWordFilter filter,
            IWordFrequencyCounter frequencyCounter,
            IWordSizeCalculator sizeCalculator,
            ILayouterFactory layouterFactory)
        {
            this.sourceResolver = sourceResolver;
            this.processor = processor;
            this.filter = filter;
            this.frequencyCounter = frequencyCounter;
            this.sizeCalculator = sizeCalculator;
            this.layouterFactory = layouterFactory;
        }

        public IReadOnlyList<WordLayout> Build(WordCloudSettings settings)
        {
            throw new NotImplementedException();
        }
    }
}