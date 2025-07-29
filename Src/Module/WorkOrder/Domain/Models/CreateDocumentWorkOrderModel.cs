using asiastencias_api.Src.Module.WorkOrders.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkOrders.Domain.Models
{
	public class CreateDocumentWorkOrderModel : ICreateDocumentWorkOrderInterface
	{
		public string? document { get; set; }
		public int? idWorkOrder { get; set; }
	}
	public class CreateDocumentWorkOrderResultModel : ICreateDocumentWorkOrderResultInterface
	{
		public bool success { get; set; }
		public int? id { get; set; }
	}
}
