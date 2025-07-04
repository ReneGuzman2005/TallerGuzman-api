using asiastencias_api.Src.Module.Accounts.Domain.Interfaces;


namespace asiastencias_api.Src.Module.Accounts.Domain
{
	public interface IAccountRepository
	{
		Task<ICreateAccountResultInterface> createAccount(ICreateAcccountInterface data);

		Task<List<IReadAcccountsResultInterface>> readAccount();

		Task<bool> updateAccount(IUpdateAcccountInterface data);

		Task<bool> deleteAccount(IDeleteAcccountInterface data);
	}
}
