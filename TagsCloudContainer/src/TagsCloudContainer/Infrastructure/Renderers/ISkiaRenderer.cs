using TagsCloudContainer.Core.Models;

namespace TagsCloudContainer.Infrastructure.Renderers
{
	public interface ISkiaRenderer
	{
		void Render(IEnumerable<Word> words, string outputPath);
	}
}
