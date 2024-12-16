using Akka.Actor;
using Akka.Event;

using DataFlux.ActorStore.Models;

using FluxCore.Models;

namespace DataFlux.ActorStore.Actors;

public class AmatCenturaActorV1_1_5 : VersionedReceiveActor
{
	protected readonly ILoggingAdapter _logging = Context.GetLogger();

	public override bool Pilot { get; protected set; } = false;
	public override string Version { get; protected set; } = "1.1.5";
	public override string Model { get; protected set; } = "AMAT_CENTURA";

	public virtual void Initialize()
	{
		Receive<TargetedMessage>(OnReceive);
	}

	public virtual void OnReceive(TargetedMessage message)
	{
		_logging.Info("[{0}] [{1}]-[{2}] [{3}] [{4}]: {5}", message.Timestamp, Model, Version,
			message.ToolName,
			message.Source, message.Content);
	}

    public AmatCenturaActorV1_1_5()
    {
		Initialize();
    }
	protected override SupervisorStrategy SupervisorStrategy()
	{
		return new OneForOneStrategy(10, TimeSpan.FromMinutes(5), x =>
		{
			if (x is ArithmeticException) return Directive.Resume;

			// Error that we have no idea what to do with
			else if (x is NullReferenceException) return Directive.Escalate;

			// Error that we can't recover from, stop the failing child
			else if (x is NotSupportedException) return Directive.Stop;

			// otherwise restart the failing child
			else return Directive.Restart;
		});
	}
}
