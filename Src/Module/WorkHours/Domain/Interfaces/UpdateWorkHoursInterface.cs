namespace asiastencias_api.Src.Module.WorkHours.Domain.Interfaces
{
	public interface IUpdateWorkHoursInterface
	{
		int id { get; set; }
		TimeSpan? endTime { get; set; }
		int totalHours { get; set; }
		int extraHours { get; set; }
	}
}
