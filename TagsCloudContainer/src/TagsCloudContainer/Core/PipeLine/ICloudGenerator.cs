namespace TagsCloudContainer.Core.PipeLine
{
	public interface ICloudGenerator
	{
		void Generate(string inputFilePath, string outputFilePath);
	}
}