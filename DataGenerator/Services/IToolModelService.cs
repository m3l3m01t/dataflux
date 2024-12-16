using DataFlux.ActorStore.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataGenerator.Services;
public interface IToolModelService
{
	bool TryGetModel(string toolName, out ToolTypeModel? toolModel);
}
