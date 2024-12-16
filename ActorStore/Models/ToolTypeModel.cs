namespace DataFlux.ActorStore.Models;
public class ToolTypeModel
{
	//public required string ActorType { get; set; }
    public required string ActorPath { get; set; }

    public required string ToolType { get; set; }

	public required int Major { get; set; }
	public required int Minor { get; set; }
	public required int Revision { get; set; }
	public required int Build { get; set; }

	public required DateTime BuildTime { get; set; }
    public bool Pilot { get; set; }
}
