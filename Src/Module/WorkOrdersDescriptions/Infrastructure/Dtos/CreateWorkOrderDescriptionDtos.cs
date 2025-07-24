namespace asiastencias_api.Src.Module.WorkOrdersDescriptions.Infrastructure.Dtos
{
	public class CreateWorkOrderDescriptionBodyDtos
	{
		[StringValidator(5, 100)]
		public string description { get; set; }
		[DecimalValidator]
		public float? amount { get; set; }
		[Required]
		[IdValidator]
		public int idWorkOrder { get; set; }
	}
}
