using FluentAssertions;
using NUnit.Framework;
using WordCloudGenerator.Words;

namespace WordCloudGeneratorTests.Words
{
    [TestFixture]
    public class LowercaseProcessor_Should
    {
        private LowercaseProcessor processor;

        [SetUp]
        public void SetUp() => processor = new LowercaseProcessor();

        [Test]
        public void Process_LowercasesInput()
        {
            processor.Process("HeLLo").Should().Be("hello");
        }

        [Test]
        public void Process_EmptyString_ReturnsEmpty()
        {
            processor.Process("").Should().BeEmpty();
        }

        [Test]
        public void Process_Null_ReturnsEmpty()
        {
            processor.Process(null).Should().BeEmpty();
        }

        [Test]
        public void Process_AlreadyLowercase_ReturnsSame()
        {
            processor.Process("word").Should().Be("word");
        }
    }
}