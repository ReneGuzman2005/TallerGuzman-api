namespace asiastencias_api.Src.Module.WorkOrdersDescriptions.Infrastructure.Dtos
{
	public class DeleteWorkOrderDescriptionParamsDtos
	{
		[Required]
		[IdValidator]
		public int id { get; set; }

	}
}
