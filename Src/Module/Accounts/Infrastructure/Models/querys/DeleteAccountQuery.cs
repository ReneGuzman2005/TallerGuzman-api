namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.querys
{
	public class DeleteAccountQuery
	{
		public static string DeleteAccount() =>

			@"UPDATE tg_account

				SET deleted_at = CURRENT_TIMESTAMP

				WHERE id = @id
				  AND username = @username
				  AND password_hash = @password;

			";
	}
}
