namespace TagsCloudVisualization.TakeRectangle.Abstractions
{
    internal interface IWordFilter
    {
        public HashSet<string> StopWords { get; set; }

        public bool IsWordValid(string word);
    }
}
