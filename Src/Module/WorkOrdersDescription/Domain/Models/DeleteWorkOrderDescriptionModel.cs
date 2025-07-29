using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrderDescription.Domain.Models
{
	public class DeleteWorkOrderDescriptionModel : IDeleteWorkOrderDescriptionInterface
	{
		public int id { get; set; }
	}
}