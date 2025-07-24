using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrderDescription.Domain.Models
{
	public class CreateWorkOrderDescriptionModel : ICreateWorkOrderDescriptionInterface
	{
		public string description { get; set; }
		public float? amount { get; set; }
		public int idWorkOrder { get; set; }
	}

	public class CreateWorkOrderDescriptionResultModel : ICreateWorkOrderDescriptionResultInterface
	{
		public bool success { get; set; }
		public int? id { get; set; }
	}
}