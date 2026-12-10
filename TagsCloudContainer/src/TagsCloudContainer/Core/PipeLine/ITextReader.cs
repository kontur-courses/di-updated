namespace TagsCloudContainer.Core.PipeLine
{
	public interface ITextReader
	{
		IEnumerable<string> ReadWords(string filePath);
	}
}