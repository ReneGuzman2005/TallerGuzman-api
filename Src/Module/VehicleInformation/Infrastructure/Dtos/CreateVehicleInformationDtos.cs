namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Dtos
{
	public class CreateVehicleInformationDtos
	{
		[Required]
		[StringValidator(6, 15)]
		public string plates { get; set; }
		[Required]
		[StringValidator(2, 20)]
		public string owner { get; set; }

		[StringValidator(10, 100)]
		public string? description { get; set; }
	}
}