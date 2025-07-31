namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Dtos
{
	public class UpdateWorkHoursBodyDtos
	{
		[TimeSpanValidator("hh\\:mm")]
		public TimeSpan? endTime { get; set; }
	}
	public class UpdateWorkHoursParamsDtos
	{
		[IdValidator]
		public int id { get; set; }
	}
}
