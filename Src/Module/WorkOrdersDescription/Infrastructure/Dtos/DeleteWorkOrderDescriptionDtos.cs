namespace asiastencias_api.Src.Module.WorkOrdersDescription.Infrastructure.Dtos
{
	public class DeleteWorkOrderDescriptionParamsDtos
	{
		[Required]
		[IdValidator]
		public int id { get; set; }

	}
}
