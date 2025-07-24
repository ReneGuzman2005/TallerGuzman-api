namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Dtos
{
	public class UpdateWorkOrderParamsDtos
	{
		[Required]
		[IdValidator]
		public int id { get; set; }
	}

	public class UpdateWorkOrderBodyDtos
	{
		[Range(1, 3)]
		public int? status { get; set; }
		public DateTime? closureDate { get; set; }
		[IdValidator]
		public int? idEmployment { get; set; }

		[IdValidator]
		public int? idVehicleInformation { get; set; }
	}
}