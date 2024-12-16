using Akka.Actor;
using Akka.Discovery;
using Akka.Event;

using DataGenerator.Services;

using FluxCore.Models;

namespace DataGenerator.Actors;
public class ModelDispatchActor : ReceiveActor
{
	//private readonly ClusterSharding _sharding;
	private readonly IToolModelService _modelService;
	private readonly ServiceDiscovery _discovery;
	private readonly ILoggingAdapter _logging = Context.GetLogger();

	public ModelDispatchActor(IToolModelService modelService)
	{
		_modelService = modelService;
		//_sharding = ClusterSharding.Get(Context.System);
		_discovery = Discovery.Get(Context.System).Default;

		Receive<TargetedMessage>(async msg =>
		{
			_logging.Info("{0}: {1}", msg.ToolName, msg.Content);
			if (_modelService.TryGetModel(msg.ToolName, out var toolModel))
			{
				if (toolModel != null)
				{
					try
					{
						var lookup = await _discovery.Lookup(
							new Lookup(toolModel.ActorPath).WithPortName("remoting").WithProtocol("tcp"),
							TimeSpan.FromSeconds(30));

						if (lookup.Addresses.Any())
						{
							var addr = lookup.Addresses.First();
							var path = string.Format("akka.tcp://{0}@{1}:{2}/user/{3}", "my-cluster", addr.Host, addr.Port, lookup.ServiceName);
							var actor = Context.ActorSelection(path);
							actor.Tell(msg);
						}

						//_logging.Warning("cannot get sharding reference of {0}/{1}", toolModel.ActorType, msg.ToolName);

					}
					catch (ArgumentException e)
					{

					}
				}
			}
			else
			{
				_logging.Warning("cannot get ToolType info of {0}", msg.ToolName);
			}
		});
	}

	protected override void PreStart()
	{
		base.PreStart();
	}
}
