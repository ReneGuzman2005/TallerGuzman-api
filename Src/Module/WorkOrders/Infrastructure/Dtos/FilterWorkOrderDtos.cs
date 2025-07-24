namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Dtos
{
	public class FilterWorkOrderParamsDtos
	{

		[StringValidator(6, 15)]
		public string? plates { get; set; }

		[StringValidator(2, 20)]
		public string? owner { get; set; }

		[StringValidator(2, 20)]
		public string? employmentName { get; set; }

		[DateValidator("dd/MM/yyyy")]
		public DateTime? createdAt { get; set; }
	}
}