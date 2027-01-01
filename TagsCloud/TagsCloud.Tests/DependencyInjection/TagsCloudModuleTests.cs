using System.Drawing;
using Autofac;
using FluentAssertions;
using TagsCloud.Core.Converters;
using TagsCloud.Core.DependencyInjection;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Models;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.Rendering.Colorers;
using TagsCloud.Core.Rendering.Exporters;
using TagsCloud.Core.WordExtractors;
using TagsCloud.Core.WordPreprocessing;

namespace TagsCloud.Tests.DependencyInjection;

[TestFixture]
public class TagsCloudModuleTests
{
    [Test]
    public void Container_ShouldResolvePipelineAndExtensions()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<TagsCloudModule>();
        using var container = builder.Build();

        var inputExtensions = container.Resolve<IEnumerable<IDocumentConverter>>()
            .SelectMany(converter => converter.SupportedExtensions);
        var extractionModes = container.Resolve<IEnumerable<IWordExtractor>>()
            .Select(extractor => extractor.Mode);
        var layoutAlgorithms = container.Resolve<IEnumerable<ILayouterFactory>>()
            .Select(factory => factory.AlgorithmName);
        var coloringStrategies = container.Resolve<IEnumerable<IWordColorer>>()
            .Select(colorer => colorer.Name);
        var outputFormats = container.Resolve<IEnumerable<ICloudExporter>>()
            .SelectMany(exporter => exporter.SupportedExtensions);

        inputExtensions.Should().OnlyHaveUniqueItems()
            .And.Contain([".docx", ".htm", ".html", ".txt"]);
        extractionModes.Should().OnlyHaveUniqueItems()
            .And.Contain("lines");
        layoutAlgorithms.Should().OnlyHaveUniqueItems()
            .And.Contain("circular");
        coloringStrategies.Should().OnlyHaveUniqueItems()
            .And.Contain([
                FrequencyGradientWordColorer.StrategyName,
                PaletteWordColorer.StrategyName,
                RadialGradientWordColorer.StrategyName,
                SingleColorWordColorer.StrategyName
            ]);
        outputFormats.Should().OnlyHaveUniqueItems()
            .And.Contain([".bmp", ".jpeg", ".jpg", ".png"]);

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

        var coloringStrategies = container.Resolve<IEnumerable<IWordColorer>>()
            .Select(colorer => colorer.Name);
        var renderer = container.Resolve<IBitmapCloudRenderer>();

        coloringStrategies.Should().Contain([
            FrequencyGradientWordColorer.StrategyName,
            PaletteWordColorer.StrategyName,
            RadialGradientWordColorer.StrategyName,
            SingleColorWordColorer.StrategyName,
            "external-test"
        ]);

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

        public IReadOnlyList<Color> GetColors(CloudLayout layout, CloudGenerationSettings settings)
        {
            var colors = new Color[layout.Words.Count];
            Array.Fill(colors, Color.DarkMagenta);
            return colors;
        }
    }
}
