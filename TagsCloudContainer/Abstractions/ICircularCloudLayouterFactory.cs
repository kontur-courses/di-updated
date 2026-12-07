namespace TagsCloudContainer.Abstractions;

public interface ICircularCloudLayouterFactory
{
    ICircularCloudLayouter CreateNewLayouter(int imageWidth, int imageHeight, double spiralStep, double radiusOffset, int indent);
}
