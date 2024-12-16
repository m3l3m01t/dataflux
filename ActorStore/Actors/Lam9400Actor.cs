using Akka.Event;

using DataFlux.ActorStore.Models;

using FluxCore.Models;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataFlux.ActorStore.Actors;
public class Lam9400Actor : VersionedReceiveActor
{
    private readonly ILoggingAdapter _logging = Context.GetLogger();
	public override bool Pilot { get; protected set; } = false;
	public override string Version { get; protected set; } = "1.0.1";
	public override string Model { get; protected set; } = "LAM_9400";

    public Lam9400Actor()
    {
        Receive<TargetedMessage>(x =>
        {
            _logging.Info("{0} v{1} - {2}", Model, Version, JsonConvert.SerializeObject(x));
        });
    }
}
