using asiastencias_api.Src.Module.EmploymentSalary.Domain;
using asiastencias_api.Src.Module.EmploymentSalary.Domain.Interfaces;
using asiastencias_api.Src.Module.EmploymentSalary.Domain.models;
using asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models.Querys;

namespace asiastencias_api.Src.Module.EmploymentSalary.Infrastructure.Models
{
	public class EmploymentSalaryModel : IEmploymentSalaryRepository
	{
		public readonly Idb db;
		public EmploymentSalaryModel(Idb _db)
		{
			db = _db;
		}

		public async Task<ICreateEmploymentSalaryResultInterface> createEmploymentSalary(ICreateEmploymentSalaryInterface data)
		{
			try
			{
				using var connection = db.db();

				var parament = new
				{
					idEmployment = data.idEmployment,
					salaryMonth = data.salaryMonth,
					salaryHours = data.salaryHours,
					salaryExtraHours = data.salaryExtraHours,
					standardDailyHours = data.standardDailyHours,
				};

				var id = await connection.ExecuteScalarAsync<int?>(CreateEmploymentSalaryQuery.CreateEmploymentSalary(), parament);
				return new CreateEmploymentSalaryResultModel
				{
					success = id != null,
					id = id,
				};
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.createAccount");
				throw;
			}
		}

		public async Task<List<IReadEmploymentsSalaryResultInterface>> readEmploymentsSalary()
		{
			try
			{
				using var connection = db.db();

				var result = await connection.QueryAsync<ReadEmploymentSalaryModel>(ReadEmploymentsSalaryQuery.ReadEmploymentsSalary());

				return result.ToList<IReadEmploymentsSalaryResultInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readEmploymentSalary");
				throw;
			}
		}

		public async Task<bool> updateEmploymentSalary(IUpdateEmploymentSalaryInterface data)
		{
			try
			{
				using var connection = db.db();

				var paramet = new UpdateEmploymentSalaryModel
				{
					id = data.id,
					salaryMonth = data.salaryMonth,
					salaryHours = data.salaryHours,
					salaryExtraHours = data.salaryExtraHours,
					standardDailyHours = data.standardDailyHours
				};

				var result = await connection.ExecuteAsync(UpdateEmploymentSalaryQuery.UpdateEmploymentSalary(), paramet);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.updateEmploymentSalary");
				throw;
			}
		}

		public async Task<bool> updateNewEmploymentSalary(IUpdateNewEmploymentSalaryInterface data)
		{
			try
			{
				using var connection = db.db();

				var paramet = new UpdateNewEmploymentSalaryModel
				{
					id = data.id,
					idEmployment = data.idEmployment,
					salaryMonth = data.salaryMonth,
					salaryHours = data.salaryHours,
					salaryExtraHours = data.salaryExtraHours
				};

				var result = await connection.ExecuteAsync(UpdateNewEmploymentSalaryQuery.UpdateAndInsertNewSalary(), paramet);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.updateNewEmploymentSalary");
				throw;

			}
		}

		public async Task<bool> deleteEmploymentSalary(IDeleteEmploymentSalaryInterface data)
		{
			try
			{
				using var connection = db.db();

				var paramet = new DeleteEmploymentSalaryModel
				{
					id = data.id,
				};
				var result = await connection.ExecuteAsync(DeleteEmploymentSalaryQuery.DeleteEmploymentSalary(), paramet);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.deleteEmploymentSalary");
				throw;
			}
		}
	}
}