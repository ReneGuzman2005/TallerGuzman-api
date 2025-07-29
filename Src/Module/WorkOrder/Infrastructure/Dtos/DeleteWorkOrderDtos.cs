namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Dtos
{
	public class DeleteWorkOrderDtos
	{
		[Required]
		[IdValidator]
		public int id { get; set; }
	}
}