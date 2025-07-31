namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Dtos
{
	public class ReadVehicleInformationParamsDtos
	{
		[Required]
		[StringValidator(3, 90)]
		public string? searchTerm { get; set; }

	}

}