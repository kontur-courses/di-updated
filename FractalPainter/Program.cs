using FractalPainting.Application;
using FractalPainting.Application.Actions;
using FractalPainting.Infrastructure.UiActions;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddSingleton<App>();

services.AddSingleton<IApiAction, KochFractalAction>();

 var serviceProvider = services.BuildServiceProvider();

var app = serviceProvider.GetRequiredService<App>();

await app.Run();
//1.Разминка.В классе Program сделайте так, чтобы App
//   создавался контейнером. Удалите у App конструктор без параметров
//   и сделайте так, чтобы контейнер инжектировал в App список IApiAction.