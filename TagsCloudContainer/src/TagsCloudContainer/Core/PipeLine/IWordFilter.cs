namespace TagsCloudContainer.Core.PipeLine
{
	public interface IWordFilter
	{
		bool IsValid(string word);
	}
}