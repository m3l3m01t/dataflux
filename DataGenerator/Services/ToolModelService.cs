using DataFlux.ActorStore.Models;

namespace DataGenerator.Services;

public class ToolModelService : IToolModelService
{
	public bool TryGetModel(string toolName, out ToolTypeModel? toolModel)
	{
		toolModel = null;

		if (toolName.StartsWith("BEPLL"))
		{
			toolModel = new ToolTypeModel
			{
				//ActorType = "DataFlux.ActorStore.Actors.Lam9400Actor",
				ToolType = "LAM_9400",
				//ActorPath = toolName.EndsWith('0') ? "/lam9400/pilot/v1_0_1" : "/lam9400/release/v1_0_1",
				ActorPath = "lam9400-v1_0_1",
				Pilot = toolName.EndsWith('0') ? true : false,
				BuildTime = DateTime.Now.AddMonths(-10),
				Build = 1, Major = 1, Minor = 0, Revision = 1
			};
			return true;
		}
		if (toolName.StartsWith("CCOXA0"))
		{
			toolModel = new ToolTypeModel
			{
				//ActorType = "DataFlux.ActorStore.Actors.AmatCenturaActorV1_2_1",
				ToolType = "AMAT_CENTURA",
				ActorPath = "amat_centura-v1_2_1",
				//ActorPath = "amat_centura",
				Pilot = true,
				BuildTime = DateTime.Now.AddDays(-10),
				Build = 1, Major = 1, Minor = 2, Revision = 1
			};
			return true;
		}
		else if (toolName.StartsWith("CCOXA"))
		{
			toolModel = new ToolTypeModel
			{
				//ActorType = typeof(DataFlux.ActorStore.Actors.AmatCenturaActorV1_1_5).FullName,
				ActorPath = "amat_centura-v1_1_5",
				//ActorPath = "amat_centura",
				ToolType = "AMAT_CENTURA",
				Pilot = false,
				BuildTime = DateTime.Now.AddMonths(-10),
				Build = 10, Major = 1, Minor = 1, Revision = 5
			};
			return true;
		}

		return false;
	}
}
