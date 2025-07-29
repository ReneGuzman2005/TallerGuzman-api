// File: Domain/Models/DeleteWorkOrderModel.cs
using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrder.Domain.Models
{
	public class DeleteWorkOrderModel : IDeleteWorkOrderInterface
	{
		public int id { get; set; }
	}
}