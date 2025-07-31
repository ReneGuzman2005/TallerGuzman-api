using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Domain.Models
{
	public class WorkHoursCalculatorModel : IWorkHoursCalculatorInterface
	{
		public int id { get; set; }
	}
	public class WorkHoursCalculatorResultModel : IWorkHoursCalculatorResultInterface
	{
		public TimeSpan startTime { get; set; }
		public decimal standardDailyHours { get; set; }
	}

}
