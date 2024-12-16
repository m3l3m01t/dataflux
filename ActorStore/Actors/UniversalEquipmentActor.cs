using Akka.Actor;

using FluxCore.Models;

namespace DataFlux.ActorStore.Actors;

public class UniversalEquipmentActor : ReceiveActor
{

	public UniversalEquipmentActor()
	{
		//var resolver = DependencyResolver.For(actorSystem);

		Receive<TargetedMessage>(msg =>
		{
			Console.WriteLine($"{Self.Path} : {msg.ToolName}");
			//_actorRef.Tell($"[{msg.Timestamp}] [{msg.ToolName}]: {msg.Content}");
		});
	}
}
