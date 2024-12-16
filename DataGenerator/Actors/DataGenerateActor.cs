using Akka.Actor;
using Akka.Cluster;
using Akka.Cluster.Tools.Singleton;
using Akka.Discovery;
using Akka.Event;

using DataFlux.ActorStore.Models;

using FluxCore.Models;

using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataGenerator.Actors;
public class DataGenerateActor : ReceiveActor
{
	private readonly ILoggingAdapter _logging = Context.GetLogger();
	private readonly Cluster _cluster;
	//private readonly ActorSelection _actor;
	private bool _isUp;

	//private IActorRef? _target;

	public DataGenerateActor()
	{
		_cluster = Cluster.Get(Context.System);

		_cluster.Subscribe(Self, ClusterEvent.InitialStateAsEvents, new[] { typeof(ClusterEvent.MemberUp) });
		Receive<ClusterEvent.MemberUp>(OnMemberUp);

		//var actor = Context.System.ActorSelection("akka://my-cluster/user/model-dispatcher");
		var actor = Context.ActorSelection("akka://my-cluster/user/model-dispatcher");
		//var actor = Context.ActorSelection("/user/lam9400_proxy");


		//_actor = Context.ActorSelection("/user/model-dispatcher");
		//_actor = Context.System.ActorSelection("/user/model-dispatcher");

		Receive<TargetedMessage>(x =>
		{
			actor.Tell(x);
			_logging.Info("Forwarding: {0}", x);
		});

		Receive<MemberUpModel>(x =>
		{
			Sender.Tell(new MemberUpModel { IsReply = true, IsUp = _isUp });
		});
	}

	private void OnMemberUp(ClusterEvent.MemberUp m)
	{
		if (m.Member.HasRole("client"))
		{
			Console.WriteLine("Client has successfully connected to the cluster.");
		}

	}

	protected override void PreStart()
	{
		_cluster.RegisterOnMemberUp(() =>
		{
			Console.WriteLine("This member (client) is up.");

			_isUp = true;
		});

		base.PreStart();
	}

	protected override void PostStop()
	{
		_cluster.Unsubscribe(Self);
		base.PostStop();
	}
}
