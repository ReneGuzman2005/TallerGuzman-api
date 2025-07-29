using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Domain.Models
{
	public class FilterWorkHoursModel : IFilterWorkHoursInterface
	{
		public DateTime? day { get; set; }
		public int? Week { get; set; }
		public int? fortnight { get; set; }
		public int? month { get; set; }
		public int? year { get; set; }
	}
	public class FilterWorkHoursResultModel : IFilterWorkHoursResultInterface
	{
		public int? id { get; set; }
		public string? workDate { get; set; }
		public string totalHours { get; set; }
		public string extraHours { get; set; }
		public string fullName { get; set; }
		public decimal? amountSalary { get; set; }
	}
}
