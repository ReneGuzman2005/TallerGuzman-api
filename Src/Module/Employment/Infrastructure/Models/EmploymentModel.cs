
using asiastencias_api.Src.Module.Employment.Domain;
using asiastencias_api.Src.Module.Employment.Domain.Interfaces;

using asiastencias_api.Src.Module.Employment.Domain.Models;

using asiastencias_api.Src.Module.Employment.Infrastructure.Models.Querys;


namespace asiastencias_api.Src.Module.Employment.Infrastructure.Models
{
	public class EmploymentModel : IEmploymentRepository
	{
		public readonly Idb db;

		public EmploymentModel(Idb _db)
		{
			db = _db;
		}

		public async Task<ICreateEmploymentResultInterface> createEmployment(ICreateEmploymentInterface data)
		{
			try
			{

				using var connection = db.db();

				var parament = new
				{
					idAccount = data.idAccount
				};

				var id = await connection.ExecuteScalarAsync<int?>(CreateEmploymentQuery.CreateEmployment(), parament);

				return new CreateEmploymentResultModel
				{
					success = id != null,
					id = id,
				};
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.createEmployment");
				throw;
			}
		}
		public async Task<List<IReadAllEmploymentResultInterface>> readAllEmployment()
		{
			try
			{
				using var connection = db.db();

				var result = await connection.QueryAsync<ReadAllEmploymentModel>(ReadAllEmploymentQuery.ReadAllEmployment());

				return result.ToList<IReadAllEmploymentResultInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readAllEmployment");
				throw;
			}
		}
		public async Task<IReadEmploymentResultInterface> readEmployment(IReadEmploymentInterface data)
		{
			try
			{
				using var connection = db.db();

				var parament = new ReadEmploymentModel
				{
					idAccount = data.idAccount
				};

				var result = await connection.QueryFirstOrDefaultAsync<ReadEmploymentResultModel>(ReadEmploymentQuery.ReadEmployment(), parament);

				return result;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readEmployment");
				throw;
			}
		}

		public async Task<bool> deleteEmployment(IDeleteEmploymentInterface data)
		{
			try
			{
				using var connection = db.db();

				var parament = new DeleteEmploymentModel { id = data.id };

				var result = await connection.ExecuteAsync(DeleteEmploymentQuery.DeleteEmployment(), parament);

				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.deleteEmployment");
				throw;
			}
		}
	}
}
