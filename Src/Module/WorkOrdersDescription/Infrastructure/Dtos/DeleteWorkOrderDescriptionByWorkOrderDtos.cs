namespace asiastencias_api.Src.Module.WorkOrdersDescription.Infrastructure.Dtos
{
	public class DeleteWorkOrderDescriptionByWorkOrderParamasDtos
	{
		[Required]
		[IdValidator]
		public int idWorkOrder { get; set; }
	}
}
