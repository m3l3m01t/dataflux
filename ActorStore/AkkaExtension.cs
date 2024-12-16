using Akka.Actor;
using Akka.Cluster.Tools.Singleton;
using Akka.DependencyInjection;
using Akka.Hosting;

namespace DataFlux.ActorStore;

public static class AkkaExtension
{
	public static Props RegisterActor<TActor>(this IActorRegistry registry, ActorSystem akka, Func<Props, Props> setup, string? name = null) where TActor : ActorBase
	{
		var prop = DependencyResolver.For(akka).Props<TActor>();

		var actor = akka.ActorOf(setup(prop), name);
		registry.Register<TActor>(actor);

		return prop;
	}
	public static Props RegisterActor<TActor>(this IActorRegistry registry, ActorSystem akka, string? name = null) where TActor : ActorBase
	{
		var prop = DependencyResolver.For(akka).Props<TActor>();

		var actor = akka.ActorOf(prop, name);
		registry.Register<TActor>(actor);

		return prop;
	}

	public static Props ClusterSingleton<TActor>(this ActorSystem akka, string? role = null) where TActor : ActorBase
	{
		var prop = DependencyResolver.For(akka).Props<TActor>();

		ClusterSingletonManager.Props(
						singletonProps: prop, terminationMessage: PoisonPill.Instance,
						settings: role == null ?
							ClusterSingletonManagerSettings.Create(akka) : ClusterSingletonManagerSettings.Create(akka).WithRole("worker"));
		return prop;
	}
}
