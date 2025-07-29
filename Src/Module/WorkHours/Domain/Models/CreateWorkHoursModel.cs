using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Domain.Models
{
	public class CreateWorkHoursModel : ICreateWorkHoursInterface
	{
		public int idEmployment { get; set; }
		public DateTime? workDate { get; set; }
		public TimeSpan? startTime { get; set; }
	}
	public class CreateWorkHoursResultModel : ICreateWorkHoursResultInterface
	{
		public bool success { get; set; }
		public int? id { get; set; }
	}
}
