namespace asiastencias_api.Src.Module.WorkHours.Domain.Interfaces
{
	public interface IReadWorkHoursByEmploymentDayInterface
	{
		int idEmployment { get; set; }
		DateTime day { get; set; }
	}

	public interface IReadWorkHoursByEmploymentDayResultInterface
	{
		int id { get; set; }
		TimeSpan? startTime { get; set; }
		string totalHours { get; set; }
		string fullName { get; set; }
	}
}
