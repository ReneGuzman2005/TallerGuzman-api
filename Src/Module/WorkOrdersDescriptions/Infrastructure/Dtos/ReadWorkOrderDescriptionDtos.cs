namespace asiastencias_api.Src.Module.WorkOrdersDescriptions.Infrastructure.Dtos
{
	public class ReadWorkOrderDescriptionParamsDtos
	{
		[Required]
		[IdValidator]
		public int idWorkOrder { get; set; }

	}
}
