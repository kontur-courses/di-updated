using Autofac;
using TagsCloudContainer.Clients;
using TagsCloudContainer.Infrastructure.DI;

namespace TagsCloudContainer;

public static class Program
{
	public static void Main(string[] args)
	{
		var builder = new ContainerBuilder();
		builder.RegisterModule<AppModule>();

		using var container = builder.Build();
		var client = container.Resolve<IConsoleClient>();
		client.Run(args);
	}
}