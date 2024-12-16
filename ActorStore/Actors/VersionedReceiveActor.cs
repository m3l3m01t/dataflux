using Akka.Actor;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataFlux.ActorStore.Actors;

public abstract class VersionedReceiveActor : ReceiveActor
{
	public abstract bool Pilot { get; protected set; }
	public abstract string Version { get; protected set; }
	public abstract string Model { get; protected set; }
}
