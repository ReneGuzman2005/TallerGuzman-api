using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Domain
{
	public interface IAccountRepository
	{
		Task<bool> checkUsernameExists(ICheckUsernameExists data);

		Task<ICreateAccountResultInterface> createAccount(ICreateAcccountInterface data);

		Task<ILoginResultInterface> login(ILoginInterface data);

		Task<ICreateAccessTokenResultInterface> createAccessToken(ICreateAccessTokenInterface data);

		Task<List<IReadAcccountsResultInterface>> readAccount();

		Task<bool> updateAccount(IUpdateAcccountInterface data);

		Task<bool> deleteAccount(IDeleteAcccountInterface data);

		Task<bool> deleteAccessToken(IDeleteAccessTokenInterface data);
	}
}
