using Autofac;
using Autofac.Core;

namespace TagCloudContainer;

public class ContainerConfig
{
    public static IContainer Configure(TagCloudSettings settings)
    {
        var builder = new ContainerBuilder();

        builder.RegisterInstance(settings).AsSelf().SingleInstance();
        
        builder.RegisterType<TxtFileReader>().As<IFileReader>();
        
        builder.RegisterType<LowercaseProcessor>().Named<IWordProcessor>("baseProcessor");
        var boringWords = new[] { "и", "в", "на", "он", "она", "я", "мы", "к", "с", "же", "ли" };
        builder.Register(c => new BoringWordFilter(boringWords)).Named<IWordProcessor>("baseProcessor");
            
        builder.RegisterType<WordProcessingPipeline>()
            .As<IWordProcessor>()
            .InstancePerLifetimeScope() 
            .WithParameter(
                new ResolvedParameter(
                    (pi, ctx) => pi.ParameterType == typeof(IWordProcessor[]),
                    (pi, ctx) => ctx.ResolveKeyed<IEnumerable<IWordProcessor>>("baseProcessor").ToArray()
                )
            );
            
        builder.RegisterType<WordFrequencyAnalyzer>().As<IWordFrequencyAnalyzer>();

        builder.Register(c => new CircularCloudLayouterAdapter(settings.Center)).As<ICloudLayouter>();

        builder.RegisterType<DefaultColorPalette>().As<IPalette>();
        builder.RegisterType<TagCloudRenderer>().As<ICloudVisualizer>(); 
            
        builder.RegisterType<TagCloudGenerator>().AsSelf();
        builder.RegisterType<ConsoleAppRunner>().As<IApplicationRunner>();
            
        return builder.Build();
    }
}