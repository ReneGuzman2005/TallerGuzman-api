using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Domain.Models
{
	public class ReadWorkHoursByEmploymentDayModel : IReadWorkHoursByEmploymentDayInterface
	{
		public int idEmployment { get; set; }
		public DateTime day { get; set; }
	}
	public class ReadWorkHoursByEmploymentDayResultModel : IReadWorkHoursByEmploymentDayResultInterface
	{
		public int id { get; set; }
		public string totalHours { get; set; }
		public TimeSpan? startTime { get; set; }
		public string fullName { get; set; }
	}
}
