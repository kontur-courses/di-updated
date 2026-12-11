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
        private readonly float spiralStep;
        private readonly float angleStep;
        private readonly float compactorStep;

        public SpiralLayouterFactory(float spiralStep, float angleStep, float compactorStep)
        {
            this.spiralStep = spiralStep;
            this.angleStep = angleStep;
            this.compactorStep = compactorStep;
        }

        public ILayouter Create(PointF center)
        {
            throw new NotImplementedException();
        }
    }
}