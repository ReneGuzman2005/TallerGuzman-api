using asiastencias_api.Common.PasswordHashService;
using asiastencias_api.Common.TokenService;

using asiastencias_api.Src.Module.Accounts.Domain;

using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;

using asiastencias_api.Src.Module.Accounts.Domain.Models;

using asiastencias_api.Src.Module.Accounts.Infrastructure.Models.Querys;


namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models
{
	public class AccountModel : IAccountRepository
	{
		public readonly Idb db;
		private readonly TokenService tokenService;
		private readonly PasswordHashService passwordHashService;
		public AccountModel(Idb _db, TokenService _tokenService, PasswordHashService _passwordHashService)
		{
			db = _db;
			tokenService = _tokenService;
			passwordHashService = _passwordHashService;
		}

		public async Task<bool> checkUsernameExists(ICheckUsernameExists data)
		{
			try
			{
				using var connection = db.db();

				var parament = new CheckUsernameExistsModels
				{
					username = data.username
				};

				var result = await connection.ExecuteAsync(ChecksUsernameExistsQuery.ChecksUsernameExists(), parament);

				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.checksUsernameExists");
				throw;
			}
		}
		public async Task<bool> checkEmploymentIsverified(ICheckEmploymentIsverifiedInterface data)
		{
			try
			{
				using var connection = db.db();

				var parament = new CheckEmploymentIsverifiedModel
				{
					id = data.id
				};

				var result = await connection.QueryFirstOrDefaultAsync<int?>(CheckEmploymentIsVerifiedQuery.CheckEmploymentIsVerified(), parament);
				return result == 1;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.checkEmploymentIsverified");
				throw;
			}
		}

		public async Task<ICreateAccountResultInterface> createAccount(ICreateAccountInterface data)
		{
			try
			{
				using var connection = db.db();

				var passwordHash = passwordHashService.HashPassword(data.password);

				var parament = new
				{
					fullName = data.fullName,
					email = data.email,
					username = data.username,
					password = passwordHash,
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

		public async Task<ICreateAccessTokenResultInterface> createAccessToken(ICreateAccessTokenInterface data)
		{
			try
			{
				var accessToken = tokenService.CreateAccessToken(
					data.idAccount.ToString(),
					data.username,
					data.idAppRole.ToString()
				);

				DateTime expiresAt = DateTime.UtcNow.AddHours(1);

				using var connection = db.db();

				var parament = new
				{
					accessToken = accessToken,
					expiresAt = expiresAt,
					idAccount = data.idAccount

				};

				var accessTokenResult = await connection.ExecuteScalarAsync<string?>(CreateAccessTokenQuery.CreateToken(), parament);

				return new CreateAccessTokenResultModel
				{
					success = accessTokenResult != null,
					access_token = accessToken
				};
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.createAccessToken");
				throw;
			}
		}

		public async Task<ILoginResultInterface> login(ILoginInterface data)
		{
			try
			{
				using var connection = db.db();
				var parament = new LogintWithModel { username = data.username };

				var result = await connection.QueryFirstOrDefaultAsync<LoginResultWithModel>(LoginQuery.login(), parament);

				if (result == null)
				{
					return new LoginResultWithModel { success = false };
				}

				result.success = true;

				return result;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.login");
				throw;
			}
		}

		public async Task<List<IReadAccountsResultInterface>> readAccount()
		{
			try
			{
				using var connection = db.db();

				var result = await connection.QueryAsync<ReadAccountModel>(ReadAccountQuery.ReadAccount());

				return result.ToList<IReadAccountsResultInterface>();
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.readAccount");
				throw;
			}
		}

		public async Task<bool> updateAccount(IUpdateAccountInterface data)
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

		public async Task<bool> deleteAccount(IDeleteAccountInterface data)
		{
			try
			{
				using var connection = db.db();

				var paramet = new DeleteAccountModel
				{
					id = data.id,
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

		public async Task<bool> deleteAccessToken(IDeleteAccessTokenInterface data)
		{
			try
			{
				using var connection = db.db();
				var paramet = new DeleteAccessTokenModel
				{
					id = data.id,
				};
				var result = await connection.ExecuteAsync(DeleteAccessTokenQuery.DeleteToken(), paramet);
				return result > 0;
			}
			catch (Exception ex)
			{
				logHelper.WriteLog(ex.Message, "------ERROR----- MODEL.deleteAccessToken");
				throw;
			}
		}
	}
}
