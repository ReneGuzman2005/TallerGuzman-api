
using asiastencias_api.Src.Module.Accounts.Domain;

using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;

using asiastencias_api.Src.Module.Accounts.Domain.Models;

using asiastencias_api.Src.Module.Accounts.Infrastructure.Models.querys;



namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models
{
	public class AccountModel : IAccountRepository
	{
		public readonly Idb db;

		public AccountModel(Idb _db)
		{
			db = _db;
		}

		public async Task<ICreateAccountResultInterface> createAccount(ICreateAcccountInterface data)
		{
			try
			{
				using var connection = db.db();

				var parament = new
				{
					fullName = data.fullName,
					email = data.email,
					username = data.username,
					password = data.password,
					phonePrefix = data.phonePrefix,
					phone = data.phone,
					idAppRole = data.idAppRole,
					idAppGender = data.idAppGender,
				};
				var id = await connection.ExecuteScalarAsync<int?>(CreateAccountQuery.CreateAccount(), parament);

				return new CreateAccountResultModel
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

		public async Task<List<IReadAcccountsResultInterface>> readAccount()
		{
			try
			{
				using var connection = db.db();

				var result = await connection.QueryAsync<ReadAccountModel>(ReadAccountQuery.ReadAccount);

				return result.ToList<IReadAcccountsResultInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readAccount");
				throw;
			}
		}

		public async Task<bool> updateAccount(IUpdateAcccountInterface data)
		{
			try
			{
				using var connection = db.db();

				var paramet = new UpdateAccountModel
				{
					id = data.id,
					fullName = data.fullName,
					email = data.email,
					username = data.username,
					password = data.password,
					phonePrefix = data.phonePrefix,
					phone = data.phone
				};

				var result = await connection.ExecuteAsync(UpdateAccountQuery.UpdateAccount(), paramet);
				return result > 0;

			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.updateAccount");
				throw;
			}
		}

		public async Task<bool> deleteAccount(IDeleteAcccountInterface data)
		{
			try
			{
				using var connection = db.db();
				var paramet = new DeleteAccountModel
				{
					id = data.id,
					username = data.username,
					password = data.password
				};
				var result = await connection.ExecuteAsync(DeleteAccountQuery.DeleteAccount(), paramet);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.deleteAccount");
				throw;
			}
		}
	}
}
