namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Dtos
{
	public class CreateWorkHoursBodyDtos
	{
		[Required]
		[IdValidator]
		public int idEmployment { get; set; }
		[Required]
		[DateValidator("dd/MM/yyyy")]
		public DateTime? workDate { get; set; }
		[Required]
		[TimeSpanValidator("hh\\:mm")]
		public TimeSpan? startTime { get; set; }
	}
}
