namespace asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces
{
	public interface ICreateWorkOrderDescriptionInterface
	{
		int idWorkOrder { get; set; }
		string description { get; set; }
		float? amount { get; set; }
	}

	public interface ICreateWorkOrderDescriptionResultInterface
	{
		bool success { get; set; }
		int? id { get; set; }
	}
}