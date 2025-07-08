namespace asiastencias_api.Src.Module.Accounts.Infrastructure.Models.querys
{
	public class CreateCreateAccessTokenQuery
	{
		public static string CreateToken() =>
			@"
            INSERT INTO tg_access_token
            (
                access_token,
                id_account,
                username,
                id_app_role,
                created_at
            )
            VALUES
            (
                @accessToken,
                @idAccount,
                @username,
                @idAppRole,
                CURRENT_TIMESTAMP
            )
            RETURNING access_token;
            ";
	}
}
