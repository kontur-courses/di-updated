using System.Reflection;
using Autofac;
using TagsCloud.Core.Converters;
using TagsCloud.Core.Layout;
using TagsCloud.Core.Rendering;
using TagsCloud.Core.WordExtractors;
using TagsCloud.Core.WordPreprocessing;
using Module = Autofac.Module;

namespace TagsCloud.Core.DependencyInjection;

public class TagsCloudModule(params Assembly[] additionalAssemblies) : Module
{
    private readonly Assembly[] assemblies = BuildAssemblyList(additionalAssemblies);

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
        builder.RegisterType<TagsCloudCapabilities>().As<ICloudCapabilities>().SingleInstance();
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

    private static Assembly[] BuildAssemblyList(Assembly[] additionalAssemblies)
    {
        ArgumentNullException.ThrowIfNull(additionalAssemblies);

        return
        [
            .. additionalAssemblies
                .Select(ValidateAssembly)
                .Prepend(typeof(TagsCloudModule).Assembly)
                .Distinct()
        ];
    }

    private static Assembly ValidateAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        return assembly;
    }
}
