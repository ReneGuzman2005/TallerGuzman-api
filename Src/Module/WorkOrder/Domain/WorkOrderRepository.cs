using asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkOrders.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrder.Domain.Interfaces
{
	public interface IWorkOrderRepository
	{
		Task<ICreateWorkOrderResultInterface> createWorkOrder(ICreateWorkOrderInterface data);
		Task<ICreateDocumentWorkOrderResultInterface> createDocumentWorkOrder(ICreateDocumentWorkOrderInterface data);
		Task<List<IFilterWorkOrdersResultInterface>> filterWorkOrders(IFilterWorkOrdersInterface data);
		Task<List<IReadWorkOrderInterface>> readWorkOrder();
		Task<IReadNumberWorkOrderResultInterface> readNumberWorkOrder();
		Task<bool> updateWorkOrder(IUpdateWorkOrderInterface data);
		Task<bool> deleteWorkOrder(IDeleteWorkOrderInterface data);
	}
}