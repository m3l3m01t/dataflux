using Akka.Actor;
using Akka.Event;
using Akka.Hosting;

namespace DataFlux.ActorStore.Actors;

public class AnotherActor : UntypedActor
{
	private readonly ILoggingAdapter _log = Context.GetLogger();

	public AnotherActor()
	{
		//_actor = actor.ActorRef;
	}

	protected override void OnReceive(object message)
	{
		if (message is string msg)
		{
			_log.Info("<< {0}", msg);

			//_actor.Tell(msg);
		}
	}

#if FALSE
	protected override bool Receive(object message)
	{
		if (message is string msg)
		{
			_log.Info("<< {0}", msg);

			_actor.Tell(msg);
			return true;
		}

		return false;
	}
#endif
}
