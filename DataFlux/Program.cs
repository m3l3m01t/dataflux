using Akka.Actor;
using Akka.Configuration;
using Akka.Cluster.Sharding;
using Akka.Cluster.Routing;
using Akka.Cluster;
using Akka.DependencyInjection;
using Akka.Hosting;
using Akka.Pattern;

using DataFlux.ActorStore.Actors;
using DataFlux.ActorStore;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

using Mono.Options;
using Akka.Routing;
using Akka.Cluster.Tools.Singleton;
using Akka.Discovery;

namespace DataFlux;

internal class Program
{
	private static async Task Main(string[] args)
	{
		string hoconfile = "akka-prod.conf";
		bool pilot = false;

		var options = new OptionSet()
		{
			{ "c|config=", "Hocon config file", v => hoconfile = v },
			{ "p|pilot", "run for pilot", v => pilot = v!=null },
		};

		List<string> extras;
		try
		{
			extras = options.Parse(args);
		}
		catch (OptionException e)
		{
			Console.WriteLine($"Error: {e.Message}");
			Console.WriteLine("Try 'dataflux --help' for more information.");
			return;
		}
		foreach (var extra in extras)
		{
			Console.WriteLine("arg: {0}", extra);
		}

		var host = new HostBuilder().ConfigureServices(services =>
		{

			services.AddAkka("my-cluster", (builder, sp) =>
			{
				var hocon = ConfigurationFactory.ParseString(File.ReadAllText(hoconfile));
				var setup = BootstrapSetup.Create().WithConfig(hocon);

				var di = DependencyResolverSetup.Create(sp);
				builder.AddSetup(setup).AddSetup(di)
				.AddStartup(async (akka, registry) =>
				{
					akka.RegisterOnTermination(() =>
					{
						Console.WriteLine("Actor Terminated");
					});

					//ClusterSingletonManagerSettings.Create(akka).WithRole("worker");

					//await AkkaManagement.Get(akka).Start();
				})
				.WithActors((ActorSystem akka, IActorRegistry registry, IDependencyResolver resolver) =>
				{
					//registry.RegisterActor<AnotherActor>(akka, "another-actor");
					//registry.RegisterActor<UniversalEquipmentActor>(akka, "my-actor");

					//var supervisor = BackoffSupervisor.Props(Backoff.OnStop(props, "model-dispatcher", TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(30), 0.2, 15));

					//registry.Register<ModelDispatchActor>((IActorRef?)akka.ActorOf(supervisor));

					// Cluster Sharding setup
					//var region = sharding.Start(
					//	typeName: "my-actor",
					//	entityProps: DependencyResolver.For(akka).Props<UniversalEquipmentActor>(),
					//	settings: ClusterShardingSettings.Create(akka),
					//	messageExtractor: new ToolNameExtractor(5)
					//	);
					//registry.Register<UniversalEquipmentActor>(region);

					//RegisterLam9400(akka, registry);
					//registry.RegisterActor<Lam9400Actor>(akka, "lam9400-v1_0_1");

					var prop = akka.ClusterSingleton<Lam9400Actor>();

					registry.Register<Lam9400Actor>(akka.ActorOf(prop, "lam9400-v1_0_1"));

					if (pilot)
					{
						var cluster = Cluster.Get(akka);

						registry.RegisterActor<AmatCenturaActorV1_2_1>(akka, "amat_centura-v1_2_1");
						//registry.RegisterActor<AmatCenturaActorV1_2_1>(akka,"amat_centura");
						//region = sharding.Start(
						//	typeName: typeof(AmatCenturaActorV1_2_1).FullName,
						//	entityProps: DependencyResolver.For(akka).Props<AmatCenturaActorV1_2_1>(),
						//	settings: ClusterShardingSettings.Create(akka),
						//	messageExtractor: new ToolNameExtractor(5)
						//	);
						//registry.Register<AmatCenturaActorV1_2_1>(region);

#if FALSE
						region = sharding.Start(
							//typeName: typeof(AmatCenturaActorV1_2_1).FullName,
							// typeName: "amat_centura-v1_2_1",
							typeName: "amat_centura",
							entityProps: DependencyResolver.For(akka).Props<AmatCenturaActorV1_2_1>(),
							settings: ClusterShardingSettings.Create(akka).WithRole("pilot"),
							messageExtractor: new ToolNameExtractor(5)
							);
						registry.Register<AmatCenturaActorV1_2_1>(region);
#endif
					}
#if FALSE

					region = sharding.Start(
						//typeName: typeof(AmatCenturaActorV1_1_5).FullName,
						// typeName: "amat_centura-v1_1_5",
						typeName: "amat_centura",
						entityProps: DependencyResolver.For(akka).Props<AmatCenturaActorV1_1_5>(),
						settings: ClusterShardingSettings.Create(akka).WithRole("production"),
						messageExtractor: new ToolNameExtractor(5)
						);
					registry.Register<AmatCenturaActorV1_1_5>(region);
#endif
					else
					{
						registry.RegisterActor<AmatCenturaActorV1_1_5>(akka, "amat_centura-v1_1_5");
						//registry.RegisterActor<AmatCenturaActorV1_1_5>(akka, "amat_centura");
					}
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

	private static void RegisterLam9400(ActorSystem akka, IActorRegistry registry)
	{
		var sharding = ClusterSharding.Get(akka);
		var region = sharding.Start(
			//typeName: typeof(Lam9400Actor).FullName,
			typeName: "lam9400-v1_0_1",
			entityProps: DependencyResolver.For(akka).Props<Lam9400Actor>(),
			settings: ClusterShardingSettings.Create(akka).WithRole("production"),
			messageExtractor: new ToolNameExtractor(5)
			);
		registry.Register<Lam9400Actor>(region);
	}
}