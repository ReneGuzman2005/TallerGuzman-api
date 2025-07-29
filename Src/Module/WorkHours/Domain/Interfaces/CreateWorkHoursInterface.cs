namespace asiastencias_api.Src.Module.WorkHours.Domain.Interfaces
{
	public interface ICreateWorkHoursInterface
	{
		int idEmployment { get; set; }
		DateTime? workDate { get; set; }
		TimeSpan? startTime { get; set; }
	}
	public interface ICreateWorkHoursResultInterface
	{
		bool success { get; set; }
		int? id { get; set; }
	}
}
