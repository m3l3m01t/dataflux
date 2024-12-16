using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FluxCore.Models;
public class TargetedMessage
{
	public required string ToolName { get; set; }
	public required string UserName { get; set; }
	public DateTime Timestamp { get; set; }

	public required string Source { get; set; }
	public required string Content { get; set; }

}
