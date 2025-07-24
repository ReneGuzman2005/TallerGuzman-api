namespace asiastencias_api.Src.Module.WorkOrdersDescriptions.Infrastructure.Dtos
{
	public class UpdateWorkOrderDescriptionParamsDtos
	{
		[Required]
		[IdValidator]
		public int idWorkOrder { get; set; }

	}
	public class UpdateWorkOrderDescriptionBodyDtos
	{
		[Required]
		[IdValidator]
		public int id { get; set; }
		[StringValidator(5, 100)]
		public string? description { get; set; }
		[DecimalValidator]
		public float? amount { get; set; }

	}
}
