namespace asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces
{
	public interface IUpdateWorkOrderDescriptionInterface
	{
		int id { get; set; }
		string? description { get; set; }
		float? amount { get; set; }
		int idWorkOrder { get; set; }
	}
}