namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.querys
{
	public class ChecksUsernameExistsQuery
	{
		public static string ChecksUsernameExists() =>
			@"
            SELECT 1
            FROM tg_account
            WHERE username = @username
            AND deleted_at IS NULL
            LIMIT 1;
            ";
	}
}
