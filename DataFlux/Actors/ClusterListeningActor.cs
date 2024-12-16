using Akka.Actor;
using Akka.Cluster;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataFlux.Actors;

public class ClusterListenerActor : ReceiveActor
{
	private readonly Cluster _cluster;
	public ClusterListenerActor()
	{
		_cluster = Cluster.Get(Context.System);
		_cluster.Subscribe(Self, ClusterEvent.InitialStateAsEvents, new[] { typeof(ClusterEvent.MemberUp), typeof(ClusterEvent.MemberRemoved) });
		Receive<ClusterEvent.MemberUp>(m => Console.WriteLine($"Member {m.Member.Address} is up"));
		Receive<ClusterEvent.MemberRemoved>(m => Console.WriteLine($"Member {m.Member.Address} is removed"));
	}
	protected override void PreStart()
	{
		_cluster.RegisterOnMemberUp(() =>
		{
			Console.WriteLine("This member is up");
		});
	}
	protected override void PostStop()
	{
		_cluster.Unsubscribe(Self);
	}
}
