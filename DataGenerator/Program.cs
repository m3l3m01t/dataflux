using Akka.Actor;
using Akka.Configuration;
using Akka.DependencyInjection;
using Akka.Hosting;

using DataGenerator.Services;
using DataFlux.ActorStore;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using DataGenerator.Actors;
using Akka.Cluster.Tools.Singleton;

namespace DataGenerator;

internal class Program
{
	private static async Task Main(string[] args)
	{
		string hoconfile = "akka.conf";

		var host = new HostBuilder().ConfigureServices(services =>
		{
			services.AddHostedService<MyServiceImpl>();
			services.AddSingleton<IToolModelService, ToolModelService>();

			services.AddAkka("my-cluster", (builder, sp) =>
			{
				var hocon = ConfigurationFactory.ParseString(File.ReadAllText(hoconfile));
				var setup = BootstrapSetup.Create().WithConfig(hocon);

				var di = DependencyResolverSetup.Create(sp);
				builder.AddSetup(setup).AddSetup(di)
				.AddStartup((actor, registry) =>
				{
					actor.RegisterOnTermination(() =>
					{
						Console.WriteLine("Actor Terminated");
					});
				})
				.WithActors((ActorSystem akka, IActorRegistry registry, IDependencyResolver resolver) =>
				{
					registry.RegisterActor<DataGenerateActor>(akka, "generator");
					registry.RegisterActor<ModelDispatchActor>(akka, "model-dispatcher");
					//var supervisor = BackoffSupervisor.Props(Backoff.OnStop(props, "model-dispatcher", TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(30), 0.2, 15));

					//registry.Register<ModelDispatchActor>((IActorRef?)akka.ActorOf(supervisor));

					// Cluster Sharding setup

					akka.ActorOf(ClusterSingletonProxy.Props(singletonManagerPath: "/user/lam9400-v1_0_1",
						settings: ClusterSingletonProxySettings.Create(akka)),
						//settings: ClusterSingletonProxySettings.Create(akka).WithRole("worker")),
						name: "lam9400_proxy");
				});
			});
		}).ConfigureLogging((ctx, logging) =>
		{
			logging.AddConsole();
		})
		.ConfigureAppConfiguration((ctx, app) =>
		{
			app.AddJsonFile("appsettings.json", true, true).AddCommandLine(args).AddEnvironmentVariables();
		});

		await host.RunConsoleAsync();
	}
}
