using TagsCloudContainer.Core.PipeLine;

namespace TagsCloudContainer.Infrastructure.Filters
{
	public class BoringWordsFilter : IWordFilter
	{
		// Список скучных слов (в будущем можно вынести)
		private readonly HashSet<string> _boringWords = new()
		{
			"и", "в", "на", "с", "по", "не", "что", "он", "она", "оно", "они"
		};

		public bool IsValid(string word)
		{
			// TODO реализовать проверку
			return !_boringWords.Contains(word.ToLower());
		}
	}
}