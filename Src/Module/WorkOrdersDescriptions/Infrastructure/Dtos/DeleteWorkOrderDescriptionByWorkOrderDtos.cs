namespace asiastencias_api.Src.Module.WorkOrdersDescriptions.Infrastructure.Dtos
{
	public class DeleteWorkOrderDescriptionByWorkOrderParamasDtos
	{
		[Required]
		[IdValidator]
		public int idWorkOrder { get; set; }
	}
}
