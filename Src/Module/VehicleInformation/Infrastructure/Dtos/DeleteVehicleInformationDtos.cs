namespace asiastencias_api.Src.Module.VehicleInformation.Infrastructure.Dtos
{
	public class DeleteVehicleInformationDtos
	{
		[Required]
		[IdValidator]
		public int id { get; set; }
	}
}