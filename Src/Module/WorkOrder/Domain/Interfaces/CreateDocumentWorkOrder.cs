namespace asiastencias_api.Src.Module.WorkOrders.Domain.Interfaces
{
	public interface ICreateDocumentWorkOrderInterface
	{
		string document { get; set; }
		int? idWorkOrder { get; set; }
	}
	public interface ICreateDocumentWorkOrderResultInterface
	{
		bool success { get; set; }
		int? id { get; set; }

	}
}
