using Pure.DI;
using System.Diagnostics;

namespace TagsCloudConsoleVisualizator;

partial class Composition : IDisposable
{
    [Conditional("DI")]
    static void Setup() => DI.Setup(nameof(Composition))
        .DependsOn("TagsCloudContainer.CompositionBase")
        .Root<App>("App");

    public void Dispose()
    {
    }
}
