using System;
using SixLabors.ImageSharp;
using TagsCloudVisualization.Density;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Spiral;
using WordCloudGenerator.Layout.Interfaces;

namespace WordCloudGenerator.Layout
{
    internal class SpiralLayouterFactory : ILayouterFactory
    {
        public ILayouter Create(PointF center)
            => new CircularCloudLayouter(center);
    }
}