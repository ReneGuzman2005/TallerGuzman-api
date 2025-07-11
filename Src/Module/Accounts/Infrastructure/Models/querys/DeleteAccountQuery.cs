namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.Querys
{
	public class DeleteAccountQuery
	{
		public static string DeleteAccount() =>

			@"UPDATE tg_account

				SET deleted_at = CURRENT_TIMESTAMP

				WHERE id = @id
			";
	}
}
