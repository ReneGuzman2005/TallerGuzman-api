using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;

namespace asiastencias_api.Src.Module.WorkHours.Domain
{
	public interface IWorkHoursRepository
	{
		Task<ICreateWorkHoursResultInterface> createWorkHours(ICreateWorkHoursInterface data);
		Task<List<IFilterWorkHoursResultInterface>> filterWorkHours(IFilterWorkHoursInterface data);
		Task<IReadWorkHoursByEmploymentDayResultInterface> readWorkHoursByEmploymentDay(IReadWorkHoursByEmploymentDayInterface data);
		Task<IWorkHoursCalculatorResultInterface> WorkHoursCalculator(IWorkHoursCalculatorInterface data);
		Task<bool> updateWorkHours(IUpdateWorkHoursInterface data);
	}
}
