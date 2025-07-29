namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Dtos
{
	public class ReadWorkHoursByEmploymentDayParamsDtos
	{
		[IdValidator]
		public int idEmployment { get; set; }
	}
}
