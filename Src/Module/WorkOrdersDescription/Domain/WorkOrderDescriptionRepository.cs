using asiastencias_api.Src.Module.WorkOrderDescription.Domain.Interfaces;


namespace asiastencias_api.Src.Module.WorkOrderDescription.Domain
{
	public interface IWorkOrderDescriptionRepository
	{
		Task<ICreateWorkOrderDescriptionResultInterface> createWorkOrderDescriptions(List<ICreateWorkOrderDescriptionInterface> data);
		Task<List<IReadWorkOrderDescriptionResultInterface>> readWorkOrderDescriptions(IReadWorkOrderDescriptionInterface data);
		Task<bool> updateWorkOrderDescriptions(List<IUpdateWorkOrderDescriptionInterface> data);
		Task<bool> deleteWorkOrderDescriptions(IDeleteWorkOrderDescriptionInterface data);
		Task<bool> deleteWorkOrderDescriptionsByWorkOrder(IDeleteWorkOrderDescriptionByWorkOrderInterface data);
	}
}