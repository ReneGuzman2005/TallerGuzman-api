using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrderDescription.Domain.Models
{
	public class DeleteWorkOrderDescriptionByWorkOrderModel : IDeleteWorkOrderDescriptionByWorkOrderInterface
	{
		public int idWorkOrder { get; set; }
	}
}