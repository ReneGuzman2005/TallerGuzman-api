using asiastencias_api.Src.Module.WorkHours.Domain;
using asiastencias_api.Src.Module.WorkHours.Domain.Interfaces;
using asiastencias_api.Src.Module.WorkHours.Domain.Models;
using asiastencias_api.Src.Module.WorkHours.Infrastructure.Models.Querys;


namespace asiastencias_api.Src.Module.WorkHours.Infrastructure.Models
{
	public class WorkHoursModel : IWorkHoursRepository
	{
		public readonly Idb db;

		public WorkHoursModel(Idb _db)
		{
			db = _db;
		}

		public async Task<ICreateWorkHoursResultInterface> createWorkHours(ICreateWorkHoursInterface data)
		{
			try
			{
				using var connection = db.db();
				var parameters = new CreateWorkHoursModel()
				{
					idEmployment = data.idEmployment,
					workDate = data.workDate,
					startTime = data.startTime
				};

				var id = await connection.ExecuteScalarAsync<int?>(CreateWorkHoursQuery.CreateWorkHours(), parameters);

				return new CreateWorkHoursResultModel
				{
					success = id != null,
					id = id,
				};
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.createWorkHours");
				throw;
			}
		}

		public async Task<List<IFilterWorkHoursResultInterface>> filterWorkHours(IFilterWorkHoursInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new DynamicParameters();
				parameters.Add("day", data.day, DbType.Date);
				parameters.Add("Week", data.Week, DbType.Int32);
				parameters.Add("fortnight", data.fortnight, DbType.Int32);
				parameters.Add("month", data.month, DbType.Int32);
				parameters.Add("year", data.year, DbType.Int32);


				var result = await connection.QueryAsync<FilterWorkHoursResultModel>(FilterWorkHoursQuery.FilterWorkHours(), parameters);

				return result.ToList<IFilterWorkHoursResultInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.filterWorkHours");
				throw;
			}
		}

		public async Task<IReadWorkHoursByEmploymentDayResultInterface> readWorkHoursByEmploymentDay(IReadWorkHoursByEmploymentDayInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new ReadWorkHoursByEmploymentDayModel
				{
					idEmployment = data.idEmployment,
					day = data.day
				};

				var result = await connection.QueryFirstOrDefaultAsync<ReadWorkHoursByEmploymentDayResultModel>(ReadWorkHoursByEmploymentDayQuery.ReadWorkHoursByEmploymentDay(), parameters);

				return result;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readWorkHoursByEmploymentDay");
				throw;
			}
		}

		public async Task<bool> updateWorkHours(IUpdateWorkHoursInterface data)
		{
			try
			{
				using var connection = db.db();

				var parameters = new UpdateWorkHoursModel
				{
					id = data.id,
					endTime = data.endTime,
					totalHours = data.totalHours,
					extraHours = data.extraHours
				};

				var result = await connection.ExecuteAsync(UpdateWorkHoursQuery.UpdateWorkHours(), parameters);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.updateWorkHours");
				throw;
			}
		}
		public async Task<IWorkHoursCalculatorResultInterface> WorkHoursCalculator(IWorkHoursCalculatorInterface data)
		{
			try
			{
				using var connection = db.db();
				var parameters = new WorkHoursCalculatorModel
				{
					id = data.id,
				};
				var result = await connection.QueryFirstOrDefaultAsync<WorkHoursCalculatorResultModel>(WorkHoursCalculatorQuery.workHoursCalculator(), parameters);

				return result;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.workHoursCalculator");
				throw;
			}
		}
	}
}