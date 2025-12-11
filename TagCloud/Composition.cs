using Pure.DI;
using TagCloud;

internal partial class Composition
{
    private static void Setup()
    {
        DI.Setup("Composition")
            .Bind<ISpiral>().To<Spiral>()
            .Bind<ICircularCloudLayouter>().To<CircularCloudLayouter>()
            .Root<ICircularCloudLayouter>("CircularCloudLayouter");
    }
}