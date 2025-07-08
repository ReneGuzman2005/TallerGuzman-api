namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.querys
{
	public class LoginQuery
	{
		public static string login() =>
			@"
            SELECT
                id AS idAccount,
                password_hash AS passwordHash,
                is_active AS isActive,
                id_app_role AS idAppRole
            FROM
                tg_account
            WHERE
                username = @username
                AND deleted_at IS NULL
            LIMIT 1;
            ";
	}
}
