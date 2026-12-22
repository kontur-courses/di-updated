using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using TagsCloudVisualization.Layout;
using WordCloudGenerator.Layout;

namespace WordCloudGeneratorTests.Layout
{
    [TestFixture]
    public class SpiralLayouterFactory_Should
    {
        [Test]
        public void Create_ReturnsCircularCloudLayouter()
        {
            var factory = new SpiralLayouterFactory();

            var layouter = factory.Create(new PointF(0, 0));

            layouter.Should().BeOfType<CircularCloudLayouter>();
        }

        [Test]
        public void Create_ReturnsNewInstanceEachTime()
        {
            var factory = new SpiralLayouterFactory();

            var first = factory.Create(new PointF(0, 0));
            var second = factory.Create(new PointF(0, 0));

            first.Should().NotBeSameAs(second);
        }
    }
}