using System.Reflection;
using Autofac;
using TagsCloud.Core.Converters;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.Rendering.Colorers;
using TagsCloud.Core.Rendering.Exporters;
using TagsCloud.Core.WordExtractors;
using TagsCloud.Core.WordPreprocessing;
using TagsCloud.Core.WordPreprocessing.Filters;
using Module = Autofac.Module;

namespace TagsCloud.Core.DependencyInjection;

public class TagsCloudModule(params Assembly[] additionalAssemblies) : Module
{
    private readonly Assembly[] assemblies =
        [.. additionalAssemblies.Prepend(typeof(TagsCloudModule).Assembly).Distinct()];

    public TagsCloudModule() : this([])
    {
    }

    protected override void Load(ContainerBuilder builder)
    {
        RegisterImplementations<IDocumentConverter>(builder);
        RegisterImplementations<IWordExtractor>(builder);
        RegisterImplementations<IWordNormalizer>(builder);
        RegisterImplementations<IWordFilter>(builder);
        RegisterImplementations<IBoringWordsProvider>(builder);
        RegisterImplementations<ILayouterFactory>(builder);
        RegisterImplementations<IWordColorer>(builder);
        RegisterImplementations<ICloudExporter>(builder);

        builder.RegisterType<FileDocumentLoader>().As<IDocumentLoader>().SingleInstance();
        builder.RegisterType<WordFrequencyCounter>().As<IWordFrequencyCounter>().SingleInstance();
        builder.RegisterType<LinearFontSizeCalculator>().As<IFontSizeCalculator>().SingleInstance();
        builder.RegisterType<GraphicsTextMeasurer>().As<ITextMeasurer>().SingleInstance();
        builder.RegisterType<CloudLayoutBuilder>().As<ICloudLayoutBuilder>().SingleInstance();
        builder.RegisterType<BitmapCloudRenderer>().As<IBitmapCloudRenderer>().SingleInstance();

        builder.RegisterType<TextAnalyzer>().As<ITextAnalyzer>().SingleInstance();
        builder.RegisterType<CloudGenerator>().As<ICloudGenerator>().SingleInstance();
    }

    private void RegisterImplementations<TInterface>(ContainerBuilder builder)
        where TInterface : notnull
    {
        builder.RegisterAssemblyTypes(assemblies)
            .Where(type => type is { IsClass: true, IsAbstract: false, IsVisible: true }
                && typeof(TInterface).IsAssignableFrom(type))
            .As<TInterface>()
            .SingleInstance();
    }
}
