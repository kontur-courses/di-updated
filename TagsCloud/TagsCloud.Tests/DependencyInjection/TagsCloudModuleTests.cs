using System.Drawing;
using Autofac;
using FluentAssertions;
using TagsCloud.Core;
using TagsCloud.Core.DependencyInjection;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.WordPreprocessing;

namespace TagsCloud.Tests.DependencyInjection;

[TestFixture]
public class TagsCloudModuleTests
{
    [Test]
    public void Container_ShouldResolveCapabilitiesAndCoreInterfaces()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<TagsCloudModule>();
        using var container = builder.Build();

        var capabilities = container.Resolve<ICloudCapabilities>();

        capabilities.InputExtensions.Should().Equal(".txt");
        capabilities.ExtractionModes.Should().Equal("lines");
        capabilities.LayoutAlgorithms.Should().Equal("circular");
        capabilities.ColoringStrategies.Should().Equal("single");
        capabilities.OutputFormats.Should().Equal(".png");

        container.Resolve<IBitmapCloudRenderer>().Should().NotBeNull();
        container.Resolve<IWordFrequencyCounter>().Should().NotBeNull();
        container.Resolve<IEnumerable<IWordNormalizer>>().Should().ContainSingle()
            .Which.Should().BeOfType<LowerCaseNormalizer>();
    }

    [Test]
    public void Container_ShouldDiscoverExtensionsFromAdditionalAssemblies()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule(new TagsCloudModule(typeof(ExternalPluginColorer).Assembly));
        using var container = builder.Build();

        var capabilities = container.Resolve<ICloudCapabilities>();
        var renderer = container.Resolve<IBitmapCloudRenderer>();

        capabilities.ColoringStrategies.Should().BeEquivalentTo("single", "external-test");

        var bounds = new Rectangle(-40, -15, 80, 30);
        var layout = new CloudLayout([new PlacedWord("plugin", 1, 20f, bounds)], bounds);
        using var bitmap = renderer.Render(layout, new CloudGenerationSettings
        {
            ImageSize = new Size(120, 80),
            BackgroundColor = Color.White,
            ColoringStrategy = "external-test"
        });

        bitmap.Size.Should().Be(new Size(120, 80));
    }

    public sealed class ExternalPluginColorer : IWordColorer
    {
        public string Name => "external-test";

        public Color GetColor(PlacedWord word, CloudLayout layout, CloudGenerationSettings settings) =>
            Color.DarkMagenta;
    }
}
