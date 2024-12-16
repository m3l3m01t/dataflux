using Akka.Actor;

namespace DataFlux.ActorStore.Actors;

public class AmatCenturaActorV1_2_1 : AmatCenturaActorV1_1_5
{
	public override bool Pilot { get; protected set; } = true;
	public override string Version { get; protected set; } = "1.2.1";

}
