using Autofac;
using TagsCloudContainer.Core.PipeLine;
using TagsCloudContainer.Infrastructure.Readers;
using TagsCloudContainer.Infrastructure.Filters;
using TagsCloudContainer.Infrastructure.Renderers;

namespace TagsCloudContainer.Infrastructure.DI
{
	public class AppModule : Module
	{
		protected override void Load(ContainerBuilder builder)
		{
			builder.RegisterType<TxtReader>().As<ITextReader>();
			builder.RegisterType<BoringWordsFilter>().As<IWordFilter>();
			builder.RegisterType<SkiaRenderer>().As<ISkiaRenderer>();
		}
	}
}
