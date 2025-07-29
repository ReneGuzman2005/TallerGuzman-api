namespace asiastencias_api.Src.Module.WorkOrder.Infrastructure.Dtos
{
	public class CreateWorkOrderDtos
	{
		[Range(1, 3)]
		public int? status { get; set; }

		[Required]
		[IdValidator]
		public int idEmployment { get; set; }

		[Required]
		[IdValidator]
		public int idVehicleInformation { get; set; }

		[fileValidator]
		public IFormFile? filePdf { get; set; }
	}
}