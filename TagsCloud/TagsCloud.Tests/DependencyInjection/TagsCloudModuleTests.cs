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

        capabilities.InputExtensions.Should().OnlyHaveUniqueItems();
        capabilities.InputExtensions.Should().Contain([".docx", ".htm", ".html", ".txt"]);
        capabilities.ExtractionModes.Should().OnlyHaveUniqueItems();
        capabilities.ExtractionModes.Should().Contain("lines");
        capabilities.LayoutAlgorithms.Should().OnlyHaveUniqueItems();
        capabilities.LayoutAlgorithms.Should().Contain("circular");
        capabilities.ColoringStrategies.Should().OnlyHaveUniqueItems();
        capabilities.ColoringStrategies.Should().Contain(["frequency", "palette", "radial", "single"]);
        capabilities.OutputFormats.Should().OnlyHaveUniqueItems();
        capabilities.OutputFormats.Should().Contain([".bmp", ".jpeg", ".jpg", ".png"]);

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

        capabilities.ColoringStrategies.Should().Contain(["frequency", "palette", "radial", "single", "external-test"]);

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
