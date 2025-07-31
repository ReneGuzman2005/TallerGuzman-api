using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Domain
{
	public interface IAccountRepository
	{
		Task<bool> checkUsernameExists(ICheckUsernameExists data);

		Task<bool> checkEmploymentIsverified(ICheckEmploymentIsverifiedInterface data);

		Task<ICreateAccountResultInterface> createAccount(ICreateAccountInterface data);

		Task<ILoginResultInterface> login(ILoginInterface data);

		Task<ICreateAccessTokenResultInterface> createAccessToken(ICreateAccessTokenInterface data);

		Task<List<IReadAccountsResultInterface>> readAccount();

		Task<bool> updateAccount(IUpdateAccountInterface data);

		Task<bool> deleteAccount(IDeleteAccountInterface data);

		Task<bool> deleteAccessToken(IDeleteAccessTokenInterface data);
	}
}
