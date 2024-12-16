using Akka.Actor;
using Akka.Hosting;

using DataFlux.ActorStore.Models;

using DataGenerator.Actors;

using FluxCore.Models;

using Microsoft.Extensions.Hosting;

namespace DataGenerator.Services;

public class MyServiceImpl : BackgroundService, IMyService
{
	private readonly IRequiredActor<DataGenerateActor> _actor;

	public MyServiceImpl(IRequiredActor<DataGenerateActor> actor)
	{
		_actor = actor;
	}

	public string GetMessage()
	{
		return "Hello from MyService";
	}
	public override async Task StartAsync(CancellationToken stoppingToken)
	{
		await base.StartAsync(stoppingToken);
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		//var actorRef = await actor.ResolveOne(TimeSpan.FromSeconds(30));
		var actor = await _actor.GetAsync(stoppingToken);

		while (!stoppingToken.IsCancellationRequested)
		{
			await Task.Delay(1000);

			try
			{
				var reply =	await actor.Ask(new MemberUpModel { IsUp = true }, TimeSpan.FromSeconds(10), stoppingToken);
				if (reply != null)
				{
					if (((MemberUpModel)reply).IsUp)
					{
						break;
					}
				}
			}
			catch (Exception e)
			{

			}
		}

		int i = 0;
		Random rnd = new Random(DateTime.Now.Millisecond);

		while (!stoppingToken.IsCancellationRequested)
		{
			await Task.Delay(1000);

			//_inbox.Send(actorRef, string.Format("[{0}] Hello from MyService", DateTime.Now ));
			//_actor.Tell(string.Format("[{0}] Hello from MyService", DateTime.Now));
			var toolPrefix = rnd.Next(1, 100) % 4 > 2 ? "BEPLL" : "CCOXA";

			actor.Tell(new TargetedMessage { Content = "Hello World", UserName = "D&D", Source = "GUI",
				ToolName = string.Format(toolPrefix + "{0:D2}", i), Timestamp = DateTime.Now });
			i = (i + 1) % 20;
		}
	}
}

