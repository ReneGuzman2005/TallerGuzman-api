namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Dtos
{
	public class ReadVehicleInformationParamsDtos
	{
		[Required]
		[IdValidator]
		public int id { get; set; }
	}

}