namespace asiastencias_api.Src.Module.WorkOrdersDescription.Infrastructure.Dtos
{
	public class ReadWorkOrderDescriptionParamsDtos
	{
		[Required]
		[IdValidator]
		public int idWorkOrder { get; set; }

	}
}
