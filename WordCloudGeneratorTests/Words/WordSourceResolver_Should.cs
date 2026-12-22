using System;
using FluentAssertions;
using NUnit.Framework;
using WordCloudGenerator.Words;
using WordCloudGenerator.Words.Interfaces;

namespace WordCloudGeneratorTests.Words
{
    [TestFixture]
    public class WordSourceResolver_Should
    {
        private WordSourceResolver resolver;

        [SetUp]
        public void SetUp()
        {
            resolver = new WordSourceResolver([new TxtWordSource()]);
        }

        [Test]
        public void Resolve_Txt_ReturnsTxtSource()
        {
            resolver.Resolve(".txt").Should().BeOfType<TxtWordSource>();
        }

        [Test]
        public void Resolve_UnknownExtension_Throws()
        {
            resolver.Invoking(r => r.Resolve(".docx"))
                .Should().Throw<NotSupportedException>();
        }

        [Test]
        public void Resolve_EmptyExtension_Throws()
        {
            resolver.Invoking(r => r.Resolve(""))
                .Should().Throw<ArgumentException>();
        }

        [Test]
        public void Ctor_NullSources_Throws()
        {
            new Action(() => new WordSourceResolver(null))
                .Should().Throw<ArgumentNullException>();
        }
    }
}