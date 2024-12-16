using Akka.Cluster.Sharding;

using DataFlux.ActorStore.Models;

using FluxCore.Models;

namespace DataFlux;
public class ToolNameExtractor : IMessageExtractor
{
	private readonly int _shards;

	public ToolNameExtractor(int shards)
    {
		_shards = shards > 0 ? shards : 5;
	}
    public string? EntityId(object message)
	{
		if (message is TargetedMessage msg)
		{
			return msg.ToolName;
		}
		return null;
	}

	public object? EntityMessage(object message)
	{
		return message;
	}

	public string? ShardId(object message)
	{
		if (message is TargetedMessage msg)
		{
			return (msg.ToolName.GetHashCode() % _shards).ToString();
		}

		return null;
	}

	public string ShardId(string entityId, object? messageHint = null)
	{
		return (entityId.GetHashCode() % _shards).ToString();
	}
}