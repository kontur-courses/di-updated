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
            if (settings is null)
                throw new ArgumentNullException();
            if (string.IsNullOrWhiteSpace(settings.SourcePath))
                throw new ArgumentException("SourcePath must be non-empty");

            var extension = Path.GetExtension(settings.SourcePath);
            var source = sourceResolver.Resolve(extension);

            var processed = source
                .ReadWords(settings.SourcePath)
                .Select(processor.Process)
                .Where(filter.ShouldKeep);

            var words = frequencyCounter.Count(processed);
            if (words.Count == 0)
                throw new InvalidOperationException("No words to build a cloud from");

            var maxFrequency = words.Max(w => w.Frequency);
            var layouter = layouterFactory.Create(settings.Center);

            var layouts = new List<WordLayout>(words.Count);
            foreach (var word in words)
            {
                var wordSize = sizeCalculator.Calculate(word, maxFrequency, settings.Render.Font);
                var rectangle = layouter.PutNextRectangle(wordSize.Size);
                layouts.Add(new (word.Text, word.Frequency, rectangle, wordSize.FontSize));
            }

            return layouts;
        }
    }
}