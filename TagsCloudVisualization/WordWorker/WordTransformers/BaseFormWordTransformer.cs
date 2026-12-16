using WeCantSpell.Hunspell;
using TagsCloudVisualization.WordWorker.Abstraction;


namespace TagsCloudVisualization.WordWorker.WordTransformers
{
    internal class BaseFormWordTransformer : IWordTransformer
    {
        public string Transform(string word)
        {
            throw new NotImplementedException();
        }

        //private static readonly Lazy<WordList> WordList = new(() =>
        //{
        //    var affFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../", "../", "../", "WordWorker\\Dictionary\\Ru\\index.aff");
        //    var dicFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../", "../", "../", "WordWorker\\Dictionary\\Ru\\index.dic");
        //    return 
        //    return WordList.CreateFromFiles(affFilePath, dicFilePath);
        //});
    }
}
