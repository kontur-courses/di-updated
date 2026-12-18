using System.Drawing;
using Autofac;
using FractalPainting.Abstractions;
using FractalPainting.Domain.Layout;
using FractalPainting.Infrastructure;
using FractalPainting.Infrastructure.FileReaders;
using FractalPainting.Infrastructure.WordFilters;
using FractalPainting.Infrastructure.WordTransformers;

namespace FractalPainting;

public class AppModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.Register((context, parameters) =>
            {
                var center = parameters.TypedAs<Point>();

                var provider = context.Resolve<ICenterPointProvider>(
                    TypedParameter.From(center));

                return new CircularCloudLayouter(provider);
            })
            .As<ICloudLayouter>()
            .InstancePerDependency();

        builder.RegisterType<CloudLayouterFactory>()
            .As<ICloudLayouterFactory>();
        
        builder.RegisterType<CircularCloudLayouter>()
            .As<ICloudLayouter>();

        builder.RegisterType<TxtFileReader>()
            .As<IFileReader>()
            .SingleInstance();
        builder.RegisterType<DocFileReader>()
            .SingleInstance();
        builder.RegisterType<DocxFileReader>()
            .SingleInstance();

        builder.Register(_ => new FixedBoringWordProvider([PartOfSpeech.Verb]))
            .As<IWordFilter>()
            .SingleInstance();
        builder.Register(_ => new UpdatableBoringWordProvider(["я", "мы", "ты", "в", "на"]))
            .As<IWordFilter>()
            .SingleInstance();

        builder.RegisterType<LowerCaseTransformer>()
            .As<IWordTransformer>()
            .SingleInstance();
        
        builder.RegisterType<WordStatisticsProvider>()
            .As<IWordStatisticsProvider>()
            .SingleInstance();

        builder.RegisterType<FileTextProcessor>();

        builder.RegisterType<WordCloudRenderer>();
        builder.RegisterType<WordCloudDataProvider>();
        builder.RegisterType<WordCloudGenerator>();
    }
}
