using FluentAssertions;
using TagsCloudVisualization.WordWorker.Abstraction;
using TagsCloudVisualization.WordWorker.WordTransformers;

namespace TagsCloudTest.WordWorkerTests
{
    [TestFixture]
    public class CompositeWordTransformerTests
    {
        [Test]
        public void Transform_NoTransformers_ReturnsWordUnchanged()
        {
            var composite = new CompositeWordTransformer(Array.Empty<IWordTransformer>());

            composite.Transform("Кот").Should().Be("Кот");
        }

        [Test]
        public void Transform_AppliesTransformersInGivenOrder()
        {
            var composite = new CompositeWordTransformer(new IWordTransformer[]
            {
                new DelegateTransformer(word => word + "1"),
                new DelegateTransformer(word => word + "2"),
                new DelegateTransformer(word => word + "3")
            });

            composite.Transform("w").Should().Be("w123");
        }

        [Test]
        public void Transform_EachTransformerGetsResultOfPreviousOne()
        {
            var composite = new CompositeWordTransformer(new IWordTransformer[]
            {
                new ToLowerWordTransformer(),
                new DelegateTransformer(word => word == "кот" ? "ok" : "lowercase was not applied")
            });

            composite.Transform("КОТ").Should().Be("ok");
        }

        private sealed class DelegateTransformer : IWordTransformer
        {
            private readonly Func<string, string> transform;

            public DelegateTransformer(Func<string, string> transform) => this.transform = transform;

            public string Transform(string word) => transform(word);
        }
    }
}
