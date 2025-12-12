namespace TagCloudContainer;

public class TagCloudGenerator
    {
        private readonly TagCloudSettings _settings;
        private readonly IFileReader _fileReader;
        private readonly IWordProcessor _wordProcessor;
        private readonly IWordFrequencyAnalyzer _frequencyAnalyzer;
        private readonly ICloudLayouter _layouter;
        private readonly ICloudVisualizer _visualizer;
        
        public TagCloudGenerator(
            TagCloudSettings settings,
            IFileReader fileReader,
            IWordProcessor wordProcessor,
            IWordFrequencyAnalyzer frequencyAnalyzer,
            ICloudLayouter layouter,
            ICloudVisualizer visualizer)
        {
            _settings = settings;
            _fileReader = fileReader;
            _wordProcessor = wordProcessor;
            _frequencyAnalyzer = frequencyAnalyzer;
            _layouter = layouter;
            _visualizer = visualizer;
        }

        public void Generate()
        {
            var rawWords = _fileReader.ReadAllWords(_settings.InputFilePath);
            var processedWords = _wordProcessor.Process(rawWords);
            var wordFrequencies = _frequencyAnalyzer.GetFrequencies(processedWords);
        }
    }