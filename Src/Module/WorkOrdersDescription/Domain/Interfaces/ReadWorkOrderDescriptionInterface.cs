namespace asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces
{
	public interface IReadWorkOrderDescriptionInterface
	{
		int idWorkOrder { get; set; }
	}

	public interface IReadWorkOrderDescriptionResultInterface
	{
		int id { get; set; }
		string description { get; set; }
		float amount { get; set; }
		int idWorkOrder { get; set; }
	}
}