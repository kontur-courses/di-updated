using FluentAssertions;
using TagsCloudVisualization.WordWorker.WordTransformers;
using WeCantSpell.Hunspell;

namespace TagsCloudTest.WordWorkerTests
{

    [TestFixture]
    public class BaseFormWordTransformerTests
    {
        private BaseFormWordTransformer transformer = null!;

        [OneTimeSetUp]
        public void LoadDictionary()
        {
            var dictionaryPath = Path.Combine(AppContext.BaseDirectory, AppSettings.DefaultDictionaryPath);
            var wordList = WordList.CreateFromFiles(dictionaryPath, Path.ChangeExtension(dictionaryPath, ".aff"));
            transformer = new BaseFormWordTransformer(wordList);
        }

        [TestCase("кошки", "кошка")]
        [TestCase("кошку", "кошка")]
        [TestCase("книгам", "книга")]
        [TestCase("столы", "стол")]
        [TestCase("домами", "дом")]
        [TestCase("словами", "слово")]
        [TestCase("облака", "облако")]
        public void Transform_Noun_ReturnsNominativeSingular(string word, string expected)
        {
            transformer.Transform(word).Should().Be(expected);
        }

        [TestCase("красивые", "красивый")]
        [TestCase("красивая", "красивый")]
        public void Transform_Adjective_ReturnsMasculineNominative(string word, string expected)
        {
            transformer.Transform(word).Should().Be(expected);
        }

        [TestCase("бежал", "бежать")]
        [TestCase("бежит", "бежать")]
        [TestCase("читаю", "читать")]
        [TestCase("читал", "читать")]
        public void Transform_Verb_ReturnsInfinitive(string word, string expected)
        {
            transformer.Transform(word).Should().Be(expected);
        }

        [TestCase("кот")]
        [TestCase("мама")]
        [TestCase("дом")]
        public void Transform_WordAlreadyInBaseForm_StaysUnchanged(string word)
        {
            transformer.Transform(word).Should().Be(word);
        }

        [TestCase("xyzzy")]
        [TestCase("слово12")]
        [TestCase("asdfghj")]
        public void Transform_UnknownWord_StaysUnchanged(string word)
        {
            transformer.Transform(word).Should().Be(word);
        }

        [Test]
        public void Transform_EmptyWord_ReturnsEmptyWord()
        {
            transformer.Transform("").Should().BeEmpty();
        }

        [Test]
        public void Transform_SameWordTwice_GivesSameResult()
        {
            transformer.Transform("кошки").Should().Be(transformer.Transform("кошки"));
        }
    }
}
